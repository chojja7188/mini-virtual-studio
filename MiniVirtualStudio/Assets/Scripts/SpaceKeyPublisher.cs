using UnityEngine;
using UnityEngine.InputSystem;

// 보내는 쪽: 스페이스바가 눌리면 채널에 방송만 한다. 누가 듣는지는 모른다.
public class SpaceKeyPublisher : MonoBehaviour
{
    [SerializeField] CommandChannel channel;   // Project 창의 채널 파일을 끌어다 넣는다

    void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            channel.Raise();
        }
    }
}
