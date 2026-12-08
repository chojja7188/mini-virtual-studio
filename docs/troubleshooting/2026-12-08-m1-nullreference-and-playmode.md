# M1 트러블슈팅: NullReferenceException과 Play 모드 함정

M1(컨트롤 패널 프로토타입)을 만들면서 Unity를 처음 쓸 때 막혔던 지점 정리.

## 1. 새 스크립트가 Rider에서 빨갛게 표시되고 참조가 전부 에러

- 증상: 새로 만든 `CommandChannel.cs`가 Rider에서 빨간색, 이 타입을 쓰는 다른 파일까지 에러.
- 원인: Rider는 Unity가 생성하는 `.csproj` 기준으로 파일을 인식한다. Unity가 아직 새 파일을 임포트하지 않아 `.meta`도, 프로젝트 등록도 없던 상태.
- 해결: Unity 창에 포커스를 주면 임포트와 프로젝트 갱신이 된다. 안 되면 `Cmd + R`.
- 교훈: 새 `.cs` 파일은 Unity를 한 번 거쳐야 IDE가 인식한다.

## 2. 실행하자마자 NullReferenceException (Inspector 연결 누락)

- 증상: Play 직후 `ColorOnPress.OnEnable`에서 `NullReferenceException`.
- 원인 1: 채널 에셋(ScriptableObject)을 만들기 전이라 `[SerializeField] CommandChannel channel` 칸이 비어 있었다.
- 원인 2: 필드 이름을 `publisher` → `channel`로 바꾸면서, 예전에 다른 오브젝트(Cube)에 붙여 둔 같은 컴포넌트의 연결이 끊겼다. Unity는 이름이 바뀐 직렬화 필드를 새 필드로 보고 값을 옮기지 않는다.
- 해결: 빈 칸을 연결하거나, 쓰지 않는 컴포넌트를 제거.
- 교훈:
  - `NullReferenceException`은 대부분 Inspector 연결 누락이다. Console 로그를 클릭하면 해당 오브젝트가 Hierarchy에서 강조된다.
  - 직렬화 필드 이름을 바꾸면 그 컴포넌트가 붙은 모든 오브젝트를 다시 확인한다. (값을 유지하려면 `[FormerlySerializedAs("이전이름")]`)
  - 선택 연결인 필드(예: `Rotator`의 속도 채널)는 `!= null` 확인 후 구독한다.

## 3. 설정 에셋 값을 바꿨는데 회전 속도가 안 바뀜

- 증상: `StudioSettings`의 회전 속도를 1 ↔ 1000으로 바꿔도 차이가 없음.
- 원인: Play 중에 값을 바꿨다. `Rotator`는 `Start()`에서 설정값을 한 번만 복사하므로 이후 변경은 반영되지 않는다.
- 해결: 정지 상태에서 값을 바꾸고 다시 Play.
- 교훈:
  - 씬 오브젝트의 Play 중 변경은 정지하면 되돌아가지만, ScriptableObject(파일)의 Play 중 변경은 그대로 저장된다.
  - 설정 에셋은 시작값(읽기 전용), 실행 중 변경은 각 컴포넌트의 변수로 분리했다.

## 4. 이벤트 구독 문법 실수

- `channel.Raised += HandleRaised();` → 괄호를 붙이면 메서드 호출 결과(void)를 넘기게 되어 컴파일 에러. 메서드 자체를 넘길 때는 괄호 없이.
- `channel.Raised = null;` → `event`는 선언한 클래스 밖에서 `+=`/`-=`만 허용한다. 다른 구독자까지 지우는 실수를 컴파일러가 막아 준다.
