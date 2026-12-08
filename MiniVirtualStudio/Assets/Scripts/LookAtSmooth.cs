using UnityEngine;

// 붙은 오브젝트가 target을 부드럽게 바라보게 한다.
public class LookAtSmooth : MonoBehaviour
{
    [SerializeField] Transform target;   // Inspector에서 바라볼 대상을 끌어다 넣는다
    [SerializeField] float speed = 5f;   // 클수록 빨리 돌아본다

    void Start()
    {
        // null 검사는 시작할 때 한 번만. 대상이 없으면 이 컴포넌트를 꺼서 Update가 안 불리게 한다.
        if (target == null)
        {
            Debug.LogWarning("[LookAtSmooth] target이 비어 있어서 꺼짐", this);
            enabled = false;
        }
    }

    void Update()
    {
        // 나 → 대상 방향 (위치 빼기 = 방향 화살표)
        Vector3 dir = target.position - transform.position;

        // 그 방향을 바라보는 회전값
        Quaternion goal = Quaternion.LookRotation(dir);

        // 지금 회전에서 목표 회전으로 매 프레임 조금씩 다가가기
        transform.rotation = Quaternion.Slerp(transform.rotation, goal, speed * Time.deltaTime);
    }
}
