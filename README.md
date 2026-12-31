# RhythmGame
**리듬게임 백엔드 — .NET 10 게임 서버.**
서버 권위 보상 산정, 멱등성·동시성 제어, Redis 랭킹, 다층 치트 방지, 부하 테스트를
Clean Architecture로 구현. (Unity 클라이언트는 검증용)

## 기술 스택
- **언어/런타임**: C# / .NET 10
- **웹**: ASP.NET Core (Controllers), JWT 인증, Scalar(OpenAPI)
- **DB**: PostgreSQL + EF Core (Npgsql)
- **캐시/랭킹**: Redis (StackExchange.Redis)
- **부하 테스트**: NBomber
- **로깅**: Serilog
- **배포**: Docker Compose (api / postgres / redis / caddy) · AWS EC2 · Caddy 자동 HTTPS

## 아키텍처 — Clean Architecture 4계층
![Architecture](./architecture.svg)

## 프로젝트 구조
Api → Controllers, DI 조립 (Composition Root) <br>
Application → UseCase, DTO, 포트(인터페이스) <br>
Domain → 엔티티, 도메인 서비스, 비즈니스 규칙 (의존성 0) <br>
Infrastructure → EF Core · Redis 구현 (Application 포트 구현 + Domain 엔티티 의존) <br>

**의존성 역전(DIP)**: Application이 인터페이스를 정의하고 Infrastructure가 구현 → **Domain/Application은 DB·Redis를 모른** 모든 의존은 안쪽(Domain)을 향함

## 핵심 기능
| 도메인 | 기능 |
|---|---|
| 인증 | 로그인(JWT/BCrypt), **구글 소셜 로그인(OIDC, PKCE 하이브리드)**, IP 무차별 시도 방지(5분 5회) |
| 곡 | 곡 목록(무료/유료·플레이 가능 여부), **레어도+이름 정렬**, **4키/6키 멀티모드 채보** |
| 재화 | 지갑 잔액, **첫 가입 시 뽑기 2회분 코인 지급**, 코인 지급 기록(`coin_grants` 테이블) |
| 가챠 | 서버에서 난수 생성(등급→곡), **미보유 곡만 추첨**(다 모은 등급은 빼고 남은 등급끼리 가중치 비율 유지, 전곡 보유 시 422), **천장(Pity)** 누적·교환, 이력 |
| 플레이 | 2단계 세션(start/complete), **키모드별 서버에서 보상 산정** |
| 치트 방지 | 판정 무결성 검증 + **시간 기반 치팅 검사** + 세션 만료·보상 중복 방지 → `suspicious_logs`(JSONB) |
| 랭킹 | Redis ZSET **키모드별 리더보드**(닉네임 조인), 내 등수 |
| 운영 | rate limit, 헬스체크, 로깅, 도커 로그 로테이션, OpenAPI 문서 |

## 설계 포인트

### 4키/6키 멀티모드 — 서버가 키모드별로 검증
곡은 6키 채보(`note_count`)와 선택적 4키 채보(`note_count_4`)를 가진다. `play/complete`가 **`keyMode`(4/6)** 를 받아 `expectedNoteCount = keyMode==4 ? note_count_4 : note_count` 로 판정·보상을 산정 → 4키 플레이가 6키 기준으로 오탐(summary_mismatch)되지 않는다.

### 멱등성 — 앱 체크 + DB UNIQUE 이중 방어
클라가 `Idempotency-Key`를 발급. 앱 레벨 조회는 순차 재시도용
동시성엔 무력함으로 **`UNIQUE(user_id, idempotency_key)` 제약**으로 중복 삽입을 차단.
> 같은 키로 수천 동시 요청 → DB엔 1행 / 1차감.

### 동시성 — 낙관적 락(version) + 트랜잭션
지갑·천장에 `version` 동시성 토큰. 동시 차감 시 두 번째 `SaveChanges`가 충돌을 감지(409). 전체는 트랜잭션으로 관리.
> **트레이드오프**: 낙관락은 충돌이 드물 때 최적. 단일 핫 행 고경합에선 충돌률 증가, 재시도률 증가. 처리량 급락
> 해당 리듬게임에서는 다중 접근 update 같은 고경합 상황은 없다고 판단

### 랭킹 — Redis ZSET (키모드별 비정규화 캐시)
`scores`가 원본이다. DB 커밋 후 Redis ZSET에 사용자별 최고점을 반영하고, 내 등수는 `ZREVRANK`로 조회한다. 곡과 키 수별로 `rank:song:{songId}:{keyMode}`를 사용한다. Easy와 Hard에는 각각 `:easy`, `:hard`를 붙인다.

#### 끝까지 걸어가고 싶어 기록 이관

- API 시작 시 `RestoreWalkToEndHardDensity`가 Hard 채보를 갱신한 다음 `MoveWalkToEndNormalScoresToHard`가 곡 ID 4의 기존 4키·6키 Normal 플레이를 같은 키 수의 Hard로 한 번만 옮긴다. 배포할 때 구버전 API의 플레이 제출을 먼저 마치고 새 API를 시작한다.
- 각 기록의 판정 합을 원래 노트 수로 사용한다. 새 노트 수는 4키 1,362개, 6키 1,437개다. 판정과 최대 콤보를 비율에 맞게 반올림하고 클리어 여부를 유지한 뒤 서버 배점으로 점수를 계산한다. 음수 또는 판정 합이 0인 기록은 제외한다. 기존 Hard 기록과 지급한 보상은 유지한다.
- 네 리더보드는 키 끝에 `:v2`를 붙인다. 캐시가 없으면 첫 조회나 제출 때 DB에서 사용자별 최고점을 불러온다. 이관 이후 플레이한 Normal 기록은 새 Normal 랭킹에 반영된다.
- 이관 전 값은 `walk_to_end_normal_score_backup`에 기록 ID별로 보관한다. 마이그레이션을 되돌리면 그 ID만 복원한다. 롤백 시에는 API를 내리고 해당 곡의 랭킹 캐시도 배포 버전에 맞춰 점검한다.

### 서버 권위 & 다층 치트 방지
점수·보상을 **클라가 보낸 숫자 대신 서버가 판정 카운트로 직접 산정**. 방어를 계층으로 쌓았다:
1. **무결성 검증** — 판정 합 ≠ 노트 수, 음수, 오버콤보 → `summary_mismatch` 등
2. **시간 기반 개연성** — 세션 시작~완료 경과가 곡 길이의 80% 미만이면 물리적으로 불가능 → `too_fast_complete`
3. 세션 만료·보상 중복 수령 차단

위반 시 `suspicious_logs`(JSONB, 조작값 기록) + 보상 거부(400).
> **한계**: `note_count`가 공개됨(채보 노트 세기, /song 조회)되고 채보가 클라에 번들되므로, "합=노트수"를 맞춘 일관된 조작(전부 Perfect)은 무결성 검증만으론 못 막는 상황 발생 실제 클라 변조(curl 재현, 클라이언트 뜯기)로 테스트
> **개선 사항** 완전 방어는 클라의 입력 타임라인을 서버가 채보에 대고 재판정하는 방식 추가 필요(`chart_hash`로 버전 고정)

### 캐시 적용 범위
읽기 많고 쓰기 드문 데이터(랭킹)만 캐시. 자주 바뀌는 개인 데이터(지갑)는 무효화 비용 때문에 캐시 안 함.

## 주요 API
| 메서드 | 경로 | 설명 |
|---|---|---|
| POST | `/auth/register` · `/auth/login` · `/auth/google` | 회원가입 / 로그인(JWT) / **구글 로그인(code 교환→JWT)** |
| GET | `/users/me` | 내 프로필 |
| GET | `/songs` | 곡 목록 (레어도+이름 정렬) |
| GET | `/me/wallet` | 지갑 잔액 |
| GET | `/me/inventory` | 보유 곡 (JOIN → DTO Projection) |
| POST | `/me/pullGacha` | 가챠 (`Idempotency-Key`) |
| GET | `/me/pity` · POST `/me/pity/exchange` | 천장 상태/교환 |
| GET | `/me/gacha/history` | 가챠 이력 |
| GET | `/me/records` | 키모드·난이도별 내 최고 정확도(%, 판정 점수 합 ÷ 만점) |
| POST | `/me/play/start` · `/me/play/complete` | 플레이 세션/결과 (**`keyMode` 포함**) |
| GET | `/ranking/songs/{id}?keyMode=` · `/ranking/songs/{id}/me?keyMode=` | **키모드별** 랭킹/내 등수 |
| GET | `/checkhealth` | 헬스체크 |

## Scalar
<img width="1865" height="643" alt="image" src="https://github.com/user-attachments/assets/acdb1015-21f7-4e4f-883a-b72767fdf095" />
<img width="1876" height="701" alt="image" src="https://github.com/user-attachments/assets/cdeb3a4a-7310-4f54-87bf-30e2407c2786" />

## 트러블슈팅 · 발견하고 수정한 버그
| 버그 | 원인 | 해결 |
|---|---|---|
| 멱등성 동시 삽입 500 누출 | UNIQUE 위반이 그대로 500 | 도메인 예외→**409**(클라 재시도→캐시 200) |
| 무료곡 가챠 중복 환불 안 됨 | 무료곡은 Inventory에 없어 `OwnsSong`=false | 무료곡을 **가챠 풀에서 제외**(`!IsFree`) |
| 빈 등급 풀 500 | SR/SSR 미시드 등급 뽑으면 빈 리스트 | 폴백 + `GachaPoolEmptyException`→**422** |
| 4키 플레이 치트 오탐 | 6키 `note_count`로 검증 | `keyMode`별 `expectedNoteCount` 분기 |
| EF 마이그레이션 트랜잭션 롤백 | HasData가 빈 `UpdateData` 생성→42601 | 마이그레이션 정리 + NOT NULL `defaultValue` |
| 치트 로그 detail 유실 | `SuspiciousLog.Create` 조건 오류 | 조건 수정(빈값만 `{}`) |

## 부하 테스트 (NBomber)
| 시나리오 | 결과 |
|---|---|
| 헬스체크 baseline | RPS = 2311.07, p95 = 12.75ms |
| 멱등성(같은 키 동시) | 수 천 건 요청 → gacha_pull **1행**, 차감 **1회** |
| 경합(다른 키 동시) | 무결성 식 성립, 이중차감 0, 500 0 |

**테스트 중 버그**: 부하테스트로 동시성 버그 발견(체크시간·사용시간 차이 TOCTOU) → UNIQUE 위반 500 누출을 409로 수정 → 재검증.

## 실행 방법
```bash
# 1) 인프라 (PostgreSQL + Redis)
docker compose up -d
# 2) DB 마이그레이션
dotnet ef database update --startup-project src/RhythmGame.Api
# 3) 서버
dotnet run --project src/RhythmGame.Api
#    API 문서: http://localhost:5258/scalar/v1
# 4) 부하 테스트
dotnet run --project tests/RhythmGame.LoadTests -c Release
```
설정: `appsettings.Development.json` (DB 연결문자열 · Redis · JWT).

## 배포 (프로덕션)
AWS EC2 + Docker Compose(api/postgres/redis/caddy). Caddy 자동 HTTPS, 시크릿은 `.env` 주입.
무중단 갱신: `git pull && docker compose up -d --build api` (postgres/redis 볼륨 유지 → 데이터 보존).
도커 로그는 `json-file` max-size/max-file 로테이션으로 디스크 폭주 방지.
![CI](https://github.com/hsp97/rhythmgame/actions/workflows/ci.yml/badge.svg)
