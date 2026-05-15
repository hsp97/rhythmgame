# RhythmGame
6키 다운스크롤 리듬게임의 게임 서버 — .NET 10 기반 포트폴리오 프로젝트.

## 기술스택
- 언어 : C# / .NET 10
- 웹 프레임워크 : ASP .NET CORE 10
- 분산시스템 : Orleans
- DB : PostgreSQL
- 캐싱 : Redis
- ORM : EF CORE + Npgsql
- 부하테스트 : NBomber


## 핵심 기능
- JWT 인증
- 재화/상점/인벤토리 시스템
- Redis 기반 랭킹
- 치트 방지 시스템
- Orleans 기반 동시성 제어

## 프로젝트 구조
\`\`\`
src/
├── RhythmGame.Domain          # 엔티티, 비즈니스 규칙 (의존성 0)
├── RhythmGame.Application     # 유스케이스, 인터페이스
├── RhythmGame.Infrastructure  # EF Core, Redis 구현
└── RhythmGame.Api             # HTTP 진입점, DI 조립
\`\`\`