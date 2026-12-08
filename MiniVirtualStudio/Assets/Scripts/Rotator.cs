using UnityEngine;

// 붙은 오브젝트를 Y축(위쪽 축) 기준으로 계속 회전시킨다.
public class Rotator : MonoBehaviour
{
    // 초당 회전 각도. [SerializeField]라서 private인데도 Inspector에서 수정 가능.
    [SerializeField] float degreesPerSecond = 30f;

    // (선택) 설정 파일을 넣으면 시작할 때 거기 값으로 덮어쓴다. 비워 두면 위 값을 그대로 쓴다.
    [SerializeField] StudioSettings settings;

    void Start()
    {
        // TODO: settings가 비어 있지 않으면, degreesPerSecond를 settings의 회전 속도로 바꾸세요.
        //       힌트 1: "비어 있지 않으면"은 Dart와 같은 != null 비교예요.
        //       힌트 2: StudioSettings.cs에서 회전 속도를 읽는 이름을 보세요.
        if (settings != null)
        {
            degreesPerSecond = settings.OrbitDegreesPerSecond;
        }

    }

    // 매 프레임 호출된다.
    void Update()
    {
        // deltaTime = 지난 프레임부터 걸린 시간(초). 곱해야 FPS와 상관없이 같은 속도로 돈다.
        transform.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f);
    }
}
