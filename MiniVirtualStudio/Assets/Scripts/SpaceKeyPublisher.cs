using System;
using UnityEngine;
using UnityEngine.InputSystem;

// 발행하는 쪽: 스페이스바가 눌리면 "눌렸다"는 이벤트만 알린다.
// 누가 듣고 있는지, 듣고 나서 뭘 하는지는 모른다.
public class SpaceKeyPublisher : MonoBehaviour
{
    // event 키워드: 밖에서는 구독(+=)/해제(-=)만 가능, 발행(Invoke)은 이 클래스 안에서만.
    public event Action<int> Pressed;

    int count;

    void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            count++;
            Pressed?.Invoke(count);   // 구독자가 없으면(null) 아무 일도 안 함
        }
    }
}
