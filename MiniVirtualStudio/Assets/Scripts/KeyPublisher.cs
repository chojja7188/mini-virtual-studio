using UnityEngine;
using UnityEngine.InputSystem;

// 보내는 쪽: 지정한 키가 눌리면 채널에 방송만 한다. 누가 듣는지는 모른다.
// (예전 이름 SpaceKeyPublisher. .meta를 같이 옮겨서 씬 연결은 그대로 유지된다)
public class KeyPublisher : MonoBehaviour
{
    [SerializeField] Key key = Key.Space;      // Inspector에서 키를 고른다
    [SerializeField] CommandChannel channel;   // Project 창의 채널 파일

    void Update()
    {
        if (Keyboard.current == null) return;

        if (Keyboard.current[key].wasPressedThisFrame)
        {
            channel.Raise();
        }
    }
}
