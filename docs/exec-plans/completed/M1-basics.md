# M1: C#·Unity 기본기

- 상태: 완료
- 시작: 2026-11-24
- 완료: 2026-12-08

## 목표
ScriptableObject + uGUI로 만든 컨트롤 패널 프로토타입. 그 과정에서 C# 기초, Transform/Quaternion, 이벤트, 프레임 루프를 익힌다.

## 범위 밖
아바타(VRM), 네트워크, 외부 이벤트. 각각 M2~M4에서 한다.

## 단계
- [x] 1. Unity Hub로 Unity 6.3 LTS(`6000.3.29f1`) 설치, Windows Build Support (Mono) 모듈 추가
- [x] 2. `MiniVirtualStudio/`에 3D URP 템플릿으로 프로젝트 생성, 템플릿 안내 파일(TutorialInfo, Readme) 삭제
- [x] 3. git 초기화, Unity `.gitignore`, GitHub public 저장소 push
- [x] 4. 코드 편집기 Rider 설치, Unity External Script Editor = Rider, Assets → Open C# Project 확인
- [x] 5. Rider 라이선스가 Non-commercial인지 확인 (처음엔 30일 평가판으로 시작됐음)
- [x] 6. 에디터 화면 익히기: 큐브 만들고 Transform 단축키(W/E/R), Play 중 값 변경
- [x] 7. 첫 C# 스크립트: 큐브를 회전시키는 MonoBehaviour (Update, Time.deltaTime, [SerializeField])
- [x] 8. C# 차이점: struct(값 타입), property (ref/out은 M2 Raycast에서 다룸)
- [x] 9. 3D 기본기: 피벗 공전 카메라, LookAt + Slerp
- [x] 10. event/Action으로 컴포넌트 간 통신 (OnEnable 구독 / OnDisable 해제)
- [x] 11. ScriptableObject 설정 에셋 + uGUI 컨트롤 패널 (M1 결과물)
  - [x] ① uGUI 버튼 배치 (Canvas, Anchor, TextMeshPro)
  - [x] ② CommandChannel(ScriptableObject 이벤트 채널)로 스페이스바·버튼 → 코 색 변경 연결
  - [x] ③ 설정값(색 목록, 회전 속도)을 ScriptableObject 설정 에셋으로 분리
  - [x] ④ Faster/Slower 버튼 + 채널로 실행 중 공전 속도 조절

## 진행 로그
- 2026-11-24: Unity 6.6으로 처음 만들었다가 LTS가 아니어서 6.3 LTS로 재생성(ADR 0001). 6.6 에디터 삭제. Rider 설치·연결까지 완료. 다음은 5번부터.
- 2026-12-08: Rider 비영리 라이선스 확인. 큐브로 에디터 조작(Scene/Game 차이, 카메라 속도) 익힘. 첫 스크립트 Rotator.cs(Update + deltaTime + SerializeField) 동작 확인. 다음은 8번.
- 2026-12-08: 9번 피벗 공전 카메라 + LookAtSmooth(빨간 코로 정면 표시), 10번 SpaceKeyPublisher → ColorOnPress 이벤트 연결 확인. 다음은 11번(M1 결과물).
- 2026-12-08: 11-①② 완료. CommandChannel로 입력(스페이스·버튼)과 반응(ColorOnPress) 분리. TODO 빈칸 직접 작성(event 괄호, -= 해제 실수 교정). 다음은 11-③.
- 2026-12-08: 11-③④ 완료. StudioSettings 설정 에셋, 속도 채널 구독 코드를 힌트 없이 작성. 변수 이름 변경으로 끊긴 Inspector 연결 때문에 NullReferenceException 발생 → 정리(docs/troubleshooting). **M1 완료.**

## 결과물

```
CameraPivot  [Rotator ← StudioSettings, OrbitFaster/SlowerChannel]
  └ Main Camera
Cube  [LookAtSmooth → Main Camera]
  └ Nose  [ColorOnPress ← ColorNextChannel, StudioSettings]
Input  [SpaceKeyPublisher → ColorNextChannel]
Canvas
  ├ ColorButton   (On Click → ColorNextChannel.Raise)
  ├ FasterButton  (On Click → OrbitFasterChannel.Raise)
  └ SlowerButton  (On Click → OrbitSlowerChannel.Raise)
```

| 스크립트 | 역할 |
|---|---|
| `Rotator` | Y축 회전. 설정 에셋에서 시작 속도, 채널로 실행 중 속도 조절 |
| `LookAtSmooth` | 대상을 Slerp로 부드럽게 바라봄 (M2 시선 처리의 원형) |
| `CommandChannel` | ScriptableObject 이벤트 채널 (ADR 0002) |
| `SpaceKeyPublisher` | 스페이스바 → 채널 발행 (Input System) |
| `ColorOnPress` | 채널 구독 → 설정 에셋의 색 목록 순환 |
| `StudioSettings` | 읽기 전용 설정 에셋 (색 목록, 공전 속도) |

## 결정 사항
- Unity 6.3 LTS 고정 (ADR 0001)
- 코드 편집기: Rider (맥에서 Visual Studio 사용 불가, Unity 연동·정적 분석이 기본 내장)
- git 루트는 저장소 최상위, Unity 프로젝트는 `MiniVirtualStudio/` 하위. Unity용 `.gitignore`는 `MiniVirtualStudio/.gitignore`
- 개인 정보는 `*.local.*` 파일에만 두고 git에서 제외
- 입력과 반응은 ScriptableObject 이벤트 채널로 분리 (ADR 0002)
- 설정 에셋은 읽기 전용 시작값, 실행 중 바뀌는 값은 각 컴포넌트 변수에 둔다
