# RhythmGame
6키 리듬게임 백엔드 — **.NET 10 게임 서버**.
서버 권위 보상 산정, 멱등성·동시성 제어, Redis 랭킹, 치트 방지, 부하 테스트
Clean Architecture로 구현

## 기술 스택
- **언어/런타임**: C# / .NET 10
- **웹**: ASP.NET Core (Controllers), JWT 인증, Scalar(OpenAPI)
- **DB**: PostgreSQL + EF Core (Npgsql)
- **캐시/랭킹**: Redis (StackExchange.Redis)
- **부하 테스트**: NBomber
- **로깅**: Serilog

## 아키텍처 — Clean Architecture 4계층
![Architecture](./architecture.svg)

## 핵심 기능
- JWT 인증
- 재화/상점/인벤토리/가챠 시스템
- play session 구분
- Redis 기반 랭킹
- 치트 방지 시스템

## 프로젝트 구조
Api → Controllers, DI 조립 (Composition Root) <br>
Application → UseCase, DTO, 포트(인터페이스) <br>
Domain → 엔티티, 도메인 서비스, 비즈니스 규칙 (의존성 0) <br>
Infrastructure → EF Core · Redis 구현 (Application 포트 구현 + Domain 엔티티 의존) <br>

**의존성 역전(DIP)**: Application이 인터페이스를 정의하고 Infrastructure가 구현 → **Domain/Application은 DB·Redis를 모른다.** 모든 의존은 안쪽(Domain)을 향한다.

## 핵심 기능
| 도메인 | 기능 |
|---|---|
| 인증 | 로그인(JWT/BCrypt), **구글 소셜 로그인(OIDC, PKCE 하이브리드)** |
| 곡 | 곡 목록(무료/유료, 플레이 가능 여부) |
| 재화 | 지갑 잔액, 코인 증감 원장(`coin_grants`) |
| 가챠 | 곡 뽑기 서버 권위 난수(등급→곡), 중복 시 코인 환불, **천장(Pity)** 누적·교환, 이력 |
| 플레이 | 2단계 세션(start/complete), **서버 권위 보상 산정** |
| 치트 방지 | 세션 만료, 보상 중복 방지, 판정 통계 이상치 + 의심 로그 |
| 랭킹 | Redis ZSET 곡별 리더보드(닉네임 조인), 내 등수 |
| 운영 | rate limit, 헬스체크, 구조적 로깅, OpenAPI 문서 |

### 멱등성 — 앱 체크 + DB UNIQUE 이중 방어
클라가 `Idempotency-Key`를 발급. 앱 레벨 조회는 순차 재시도용이지만 TOCTOU라 동시성엔 무력 → **`UNIQUE(user_id, idempotency_key)` 제약이 최후 방어선**으로 중복 삽입을 원천 차단
> 같은 키로 수천 동시 요청 → DB엔 1행 / 1차감.
### 동시성 — 낙관적 락(version) + 트랜잭션
지갑·천장에 `version` 동시성 토큰. 동시 차감 시 두 번째 `SaveChanges`가 충돌을 감지(409). 전체는 트랜잭션으로 관리.
> **트레이드오프**: 낙관락은 충돌이 드물 때 최적. 단일 핫 행 고경합에선 충돌률↑ → Orleans 단일 라이터로 해결 예정.
### 랭킹 — Redis ZSET (비정규화 캐시)
"내 등수" 조회가 SQL에선 O(N), ZSET `ZREVRANK`로 **O(log N)**. **SSoT는 `scores` 테이블**, ZSET은 DB commit 후 갱신하는 캐시(유실 시 재구축). 캐시 갱신은 best-effort(가용성 우선).
### 서버 권위 (안티 치트)
점수·보상을 **클라가 보낸 숫자 대신 서버가 판정 카운트로 직접 산정**. 결과 검증(판정 합 != 노트 수 등) 실패 시 `suspicious_logs` 기록 + 보상 거부.
### 캐시 적용 범위
읽기 많고 쓰기 드문 데이터(랭킹)만 캐시. 자주 바뀌는 개인 데이터(지갑)는 무효화 비용 때문에 캐시 안 함.

## 주요 API
| 메서드 | 경로 | 설명 |
|---|---|---|
| POST | `/auth/register` · `/auth/login` . `/auth/google` | 회원가입 / 로그인(JWT) / **구글 로그인 (code 교환 → JWT)**|
| GET | `/users/me` | 내 프로필 |
| GET | `/songs` | 곡 목록 |
| GET | `/me/wallet` | 지갑 잔액 |
| GET | `/me/inventory` | 보유 곡 (JOIN → DTO Projection) |
| POST | `/me/pullGacha` | 가챠 (`Idempotency-Key`) |
| GET | `/me/pity` · POST `/me/pity/exchange` | 천장 상태/교환 |
| GET | `/me/gacha/history` | 가챠 이력 |
| POST | `/me/play/start` · `/me/play/complete` | 플레이 세션/결과 |
| GET | `/ranking/songs/{id}` · `/ranking/songs/{id}/me` | 랭킹/내 등수 |
| GET | `/checkhealth` | | 헬스체크 |

<img width="1865" height="643" alt="image" src="https://github.com/user-attachments/assets/acdb1015-21f7-4e4f-883a-b72767fdf095" />
<img width="1876" height="701" alt="image" src="https://github.com/user-attachments/assets/cdeb3a4a-7310-4f54-87bf-30e2407c2786" />


## 부하 테스트 (NBomber)
| 시나리오 | 결과 |
|---|---|
| 헬스체크 baseline | RPS = 2311.07, <br> p95 = 12.75ms |
| 멱등성(같은 키 동시) | 수천 요청 → gacha_pull **1행**, 차감 **1회** |
| 경합(다른 키 동시) | 무결성 식 성립, <br> 이중차감 0, 500 0 |
**발견·수정한 버그**: 멱등성 동시성 테스트에서 동시 삽입 시 UNIQUE 위반이 **500**으로 새는 걸 발견 → 도메인 예외로 변환해 **409로 처리**(클라 재시도 → 캐시 200). 
> *부하테스트로 동시성 버그 발견 → 체크시간과 사용시간 차이로 인한 버그 → 수정 → 재검증*

## 실행 방법
# 1) 인프라 (PostgreSQL + Redis)
docker compose up -d
# 2) DB 마이그레이션
dotnet ef database update --startup-project src/RhythmGame.Api
# 3) 서버
dotnet run --project src/RhythmGame.Api <br>
API 문서: http://localhost:5258/scalar/v1
# 4) 부하 테스트
dotnet run --project tests/RhythmGame.LoadTests -c Release

설정: appsettings.Development.json (DB 연결문자열 · Redis · JWT).
