using UnityEngine;

// 붙은 오브젝트를 Y축(위쪽 축) 기준으로 계속 회전시킨다.
public class Rotator : MonoBehaviour
{
    // 초당 회전 각도. [SerializeField]라서 private인데도 Inspector에서 수정 가능.
    [SerializeField] float degreesPerSecond = 90f;

    // 매 프레임 호출된다.
    void Update()
    {
        // deltaTime = 지난 프레임부터 걸린 시간(초). 곱해야 FPS와 상관없이 같은 속도로 돈다.
        transform.Rotate(0f, degreesPerSecond * Time.deltaTime, 0f);
    }
}
