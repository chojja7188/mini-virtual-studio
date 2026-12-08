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
- [ ] 1. Assets 폴더 정리 (`Data/`, `Materials/`, `Scripts/`), 에디터 안에서 이동
- [ ] 2. VRoid Studio로 테스트 아바타 제작, VRM 1.0으로 내보내기 (`Assets/Avatars/`)
- [x] 3. UniVRM v0.131.4 설치 (UPM: `com.vrmc.gltf`, `com.vrmc.vrm`)
- [ ] 4. VRM 임포트, URP에서 MToon 표시 확인, 씬에 배치 (원점, 키 약 1.6m)
- [ ] 5. 표정 5종: `Vrm10Instance.Runtime.Expression`으로 전환, 채널로 연결
- [ ] 6. 시선: VRM LookAt이 카메라를 바라보게 (M1 LookAtSmooth의 실전판)
- [ ] 7. Mixamo 모션: Idle + 이모트 3종, Humanoid 리타깃, Animator 트리거 (`StringToHash`)
- [ ] 8. Cinemachine 3.x 설치, 카메라 3대(전신/상반신/얼굴) 우선순위 전환
- [ ] 9. 컨트롤 패널 UI 정리 (표정·이모트·카메라 버튼)
- [ ] 10. (선택) Animation Rigging으로 고개/손 보정

## 진행 로그
- 2026-12-08: 계획 작성. UniVRM v0.131.4(최신, Unity 2022.3+ 지원) UPM으로 추가.

## 결정 사항
- UniVRM은 UPM git URL로 버전 고정 (`#v0.131.4`). 올릴 때는 릴리스 노트 확인 후.
- VRM 1.0 사용 (VRM 0.x 패키지는 설치하지 않음)
