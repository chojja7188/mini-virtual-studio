# 0002. 입력과 반응을 ScriptableObject 이벤트 채널로 분리

- 상태: 채택
- 날짜: 2026-12-08
- 모듈: M1

## 맥락
같은 반응(예: 다음 색, 나중에는 표정 변경)이 여러 입력에서 와야 한다. 지금은 키보드와 UI 버튼, M3에서는 네트워크, M4에서는 채팅 이벤트가 들어온다.
처음에는 반응 컴포넌트가 `[SerializeField] SpaceKeyPublisher publisher`처럼 특정 발행자 타입을 직접 참조해서, UI 버튼을 연결할 수 없었다.

## 결정
`CommandChannel : ScriptableObject`(`event Action Raised` + `Raise()`)를 에셋으로 만들고, 발행자와 구독자는 둘 다 채널 에셋만 참조한다.
- 발행: 스크립트는 `channel.Raise()`, UI 버튼은 On Click에서 `CommandChannel.Raise` 지정
- 구독: `OnEnable`에서 `+=`, `OnDisable`에서 `-=`
- 명령 종류마다 채널 에셋을 하나씩 만든다 (`ColorNextChannel`, `OrbitFasterChannel`, ...)

## 검토한 대안
- 발행자 타입을 직접 참조: 가장 단순하지만 입력 수단이 늘 때마다 반응 쪽 코드를 고쳐야 한다.
- 인터페이스(`ICommandSource`): Unity 기본 Inspector는 인터페이스 타입 필드를 직렬화하지 못해 연결이 번거롭다.
- 정적(static) 이벤트 버스: 연결이 Inspector에 보이지 않고, 씬 전환이나 테스트 때 구독이 남기 쉽다.
- UnityEvent만 사용: 버튼에는 편하지만 코드에서 구독하고 해제하는 흐름이 흩어진다.

## 결과
- 입력 추가, 반응 추가가 서로의 코드를 건드리지 않는다. 연결은 Inspector에서 보인다.
- 채널 에셋이 늘어난다. 인자가 필요한 명령(예: 표정 ID)은 M2에서 `CommandChannel<T>` 형태로 확장을 검토한다.
- 네트워크 동기화(M3)는 이 채널 위가 아니라 Fusion의 상태/RPC로 처리하고, 채널은 로컬 입력과 반응 연결에만 쓴다.
