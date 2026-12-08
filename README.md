# Mini Virtual Studio

Unity 6로 만드는 버추얼 방송용 미니 스튜디오. VRM 아바타 연출, 실시간 멀티 유저 동기화, 외부 이벤트 연동, 방송 송출까지 단계별로 만든다.

## 진행 상황

| 모듈 | 내용 | 상태 |
|---|---|---|
| M1 | C#·Unity 기본기: 컨트롤 패널 프로토타입 (ScriptableObject + uGUI) | ✅ 완료 |
| M2 | 아바타·모션·카메라: VRM 로드, 표정, 이모트, Cinemachine | ⏳ 예정 |
| M3 | 실시간 네트워크: Photon Fusion 2 Shared Mode | ⏳ 예정 |
| M4 | 크리에이터 인터랙션: WebSocket 이벤트 → 리액션, OBS 송출 | ⏳ 예정 |
| M5 | 안정화·제품화: 프로파일링, 풀링, 재접속, CI, 테스트 | ⏳ 예정 |

## 구조

```
[입력: 키보드 / UI 버튼 / (채팅, 네트워크)]
            │ Raise()
            ▼
   CommandChannel (ScriptableObject 에셋)
            │ Raised 이벤트
            ▼
[반응: 색 변경 / 회전 속도 / (표정, 이모트)]
```

입력과 반응은 서로를 모르고 채널 에셋만 참조한다. 설정값은 `StudioSettings` 에셋에 모은다.

## 환경

- Unity 6.3 LTS (`6000.3.29f1`), URP
- Input System, uGUI + TextMeshPro
- Unity 프로젝트: `MiniVirtualStudio/`

## 문서

- 설계 결정: [`docs/adr/`](docs/adr/)
- 모듈별 실행 계획과 기록: [`docs/exec-plans/`](docs/exec-plans/)
- 트러블슈팅: [`docs/troubleshooting/`](docs/troubleshooting/)
