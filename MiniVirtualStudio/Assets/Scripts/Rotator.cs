using UnityEngine;

// 붙은 오브젝트를 Y축(위쪽 축) 기준으로 계속 회전시킨다.
public class Rotator : MonoBehaviour
{
    // 초당 회전 각도. [SerializeField]라서 private인데도 Inspector에서 수정 가능.
    [SerializeField] float degreesPerSecond = 90f;

    // (선택) 설정 파일을 넣으면 시작할 때 거기 값으로 덮어쓴다. 비워 두면 위 값을 그대로 쓴다.
    [SerializeField] StudioSettings settings;

    // (선택) 속도 조절 채널. 비워 두면 속도 조절 기능 없이 돌기만 한다.
    [SerializeField] CommandChannel fasterChannel;
    [SerializeField] CommandChannel slowerChannel;
    [SerializeField] float step = 30f;   // 한 번 누를 때 바뀌는 각도

    void Start()
    {
        if (settings != null)
        {
            degreesPerSecond = settings.OrbitDegreesPerSecond;
        }
    }

    void OnEnable()
    {
        // TODO 1: fasterChannel이 비어 있지 않으면, Raised에 SpeedUp을 구독하세요.
        // TODO 2: slowerChannel이 비어 있지 않으면, Raised에 SpeedDown을 구독하세요.
        //         (Cube의 Rotator처럼 채널을 안 넣은 경우도 있어서 null 확인이 필요해요)

        if (fasterChannel != null)
        {
            fasterChannel.Raised += SpeedUp;
            
        }
        if (slowerChannel != null)
        {
            slowerChannel.Raised += SpeedDown;
        }

    }

    void OnDisable()
    {
        // TODO 3: TODO 1, 2와 짝이 맞게 구독을 해제하세요.
        if (fasterChannel != null)
        {
            fasterChannel.Raised -= SpeedUp;
            
        }
        if (slowerChannel != null)
        {
            slowerChannel.Raised -= SpeedDown;
        }
    }

    void SpeedUp()
    {
        // TODO 4: degreesPerSecond를 step만큼 올리세요.
        degreesPerSecond += step;
        Debug.Log($"[Rotator] 속도 {degreesPerSecond}", this);
    }

    void SpeedDown()
    {
        // TODO 5: degreesPerSecond를 step만큼 내리세요. (0 아래로 내려가면 반대로 돌아요. 일단 그대로 둬도 OK)
        degreesPerSecond -= step;
        Debug.Log($"[Rotator] 속도 {degreesPerSecond}", this);
    }

    // 매 프레임 호출된다.
    void Update()
    {
        // deltaTime = 지난 프레임부터 걸린 시간(초). 곱해야 FPS와 상관없이 같은 속도로 돈다.
        transform.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f);
    }
}
