# M2: 아바타·모션·카메라

- 상태: 진행 중
- 시작: 2026-12-08

## 목표
v1: M1의 큐브 자리에 VRM 아바타를 세우고, 표정 5종, 이모트 3종, 카메라 3대를 버튼과 키보드로 전환한다.
입력은 M1의 CommandChannel 구조를 그대로 쓴다 (ADR 0002).

확인 방법: Play 후 버튼/키로 표정·이모트·카메라가 바뀌고, 아바타가 카메라를 바라본다.

## 범위 밖
- 얼굴 트래킹(웹캠) → R&D 과제로 따로
- 네트워크 동기화 → M3
- 외부 이벤트, 송출 → M4

## 단계
- [x] 1. Assets 폴더 정리 (`Data/`, `Materials/`, `Scripts/`), 에디터 안에서 이동
- [x] 2. VRoid Studio로 테스트 아바타 제작, VRM 1.0으로 내보내기 (`Assets/Avatars/`)
- [x] 3. UniVRM v0.131.4 설치 (UPM: `com.vrmc.gltf`, `com.vrmc.vrm`)
- [x] 4. VRM 임포트, URP에서 MToon 표시 확인, 씬에 배치 (원점, 키 약 1.6m)
- [ ] 5. 표정 5종: `Vrm10Instance.Runtime.Expression`으로 전환, 채널로 연결 ← **다음 세션은 여기부터**
  - [x] 코드 준비: `KeyPublisher`(SpaceKeyPublisher를 .meta째 이름 변경, 키 선택 가능), `ExpressionController`(Binding 배열 + 람다 구독)
  - [ ] 사용자가 `ExpressionController.Show()`의 TODO 1, 2 직접 작성 (SetWeight 0으로 전부 끄고 target만 1)
  - [ ] `Assets/Data`에 채널 6개: ExprHappy, ExprAngry, ExprSad, ExprRelaxed, ExprSurprised, ExprNeutral
  - [ ] TestAvatar에 Expression Controller 추가, Bindings 6칸 (채널 ↔ preset)
  - [ ] Input에 Key Publisher 6개 추가 (Digit1~5 → 표정 5종, Digit0 → Neutral)
  - [ ] Play: 숫자 키로 표정 전환 확인 (카메라 공전은 끄고, Main Camera 0, 1.4, -1.2 권장)
- [ ] 6. 시선: VRM LookAt이 카메라를 바라보게 (M1 LookAtSmooth의 실전판)
- [ ] 7. Mixamo 모션: Idle + 이모트 3종, Humanoid 리타깃, Animator 트리거 (`StringToHash`)
- [ ] 8. Cinemachine 3.x 설치, 카메라 3대(전신/상반신/얼굴) 우선순위 전환
- [ ] 9. 컨트롤 패널 UI 정리 (표정·이모트·카메라 버튼)
- [ ] 10. (선택) Animation Rigging으로 고개/손 보정

## 현재 씬 상태 (다음 세션 시작 시 확인)
- TestAvatar: Position 0,0,0 / Rotation 0,180,0. Cube는 비활성화(M1 결과물 보존)
- Main Camera(CameraPivot 자식): Position 0, 1.2, -3. CameraPivot Rotator는 켜져 있음
- 씬에 아바타가 없다면 저장이 안 된 것 → 4단계 배치를 다시 한다
- Game 화면이 세로로 좁아 버튼이 잘림 → 9단계에서 Canvas Scaler(Scale With Screen Size) 정리 예정

## 진행 로그
- 2026-12-08: 계획 작성. UniVRM v0.131.4(최신, Unity 2022.3+ 지원) UPM으로 추가.
- 2026-12-08: Assets 폴더 정리(Data/Materials/Avatars). Git LFS 설치(`*.vrm`, `*.fbx`). VRoid로 TestAvatar.vrm(VRM 1.0, 19MB) 제작 → `Assets/Avatars/`. URP에서 MToon 정상 표시(분홍색 없음), SpringBone 동작. 표정 프리셋 happy/angry/sad/relaxed/surprised 존재 확인. 5단계 코드만 준비하고 세션 종료.

## 결정 사항
- UniVRM은 UPM git URL로 버전 고정 (`#v0.131.4`). 올릴 때는 릴리스 노트 확인 후.
- VRM 1.0 사용 (VRM 0.x 패키지는 설치하지 않음)
- 표정 API: `vrm.Runtime.Expression.SetWeight(ExpressionKey.CreateFromPreset(preset), weight)` (v0.131.4 소스로 확인)
- 표정도 CommandChannel로 연결. 표정마다 채널 1개 (UI 버튼 On Click은 enum 인자를 못 넘겨서, 인자 없는 채널이 버튼과 바로 연결된다)
- 스크립트 이름 변경은 `.cs`와 `.meta`를 함께 옮겨 guid를 유지한다 (씬 연결 보존)
