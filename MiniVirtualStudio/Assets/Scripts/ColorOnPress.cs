using Unity.VisualScripting;
using UnityEngine;

// 받는 쪽: 채널에서 방송이 오면 다음 색으로 바꾼다. 누가 보냈는지는 모른다.
public class ColorOnPress : MonoBehaviour
{
    [SerializeField] CommandChannel channel;   // Project 창의 채널 파일을 끌어다 넣는다
    [SerializeField] Color[] colors = { Color.red, Color.green, Color.blue, Color.yellow };

    Renderer cachedRenderer;
    int index;   // 지금 몇 번째 색인지 (기본값 0)

    void Awake()
    {
        cachedRenderer = GetComponent<Renderer>();
    }

    void OnEnable()
    {
        // TODO 1: channel의 Raised 이벤트에 HandleRaised를 구독하세요.
        //         힌트: 예전 코드는 publisher.Pressed += HandlePressed; 였어요.
        channel.Raised += HandleRaised;

    }

    void OnDisable()
    {
        // TODO 2: 구독을 해제하세요. (TODO 1과 짝)
        channel.Raised -= HandleRaised;
    }

    void HandleRaised()
    {
        // TODO 3: index를 1 올리고, 다음 색으로 바꾸세요.
        //         힌트 1: 1 올리기는 Dart와 같아요.
        //         힌트 2: 예전 코드는 cachedRenderer.material.color = colors[count % colors.Length]; 였어요.
        index = (index + 1) % colors.Length;
        cachedRenderer.material.color = colors[index]; 

        Debug.Log($"[ColorOnPress] {index}번째 색", this);
    }
}
