using UnityEngine;

// 받는 쪽: 채널에서 방송이 오면 다음 색으로 바꾼다. 누가 보냈는지는 모른다.
public class ColorOnPress : MonoBehaviour
{
    [SerializeField] CommandChannel channel;    // Project 창의 채널 파일
    [SerializeField] StudioSettings settings;   // Project 창의 설정 파일 (색 목록이 여기 있다)

    Renderer cachedRenderer;
    int index;

    void Awake()
    {
        cachedRenderer = GetComponent<Renderer>();
    }

    void OnEnable()  { channel.Raised += HandleRaised; }
    void OnDisable() { channel.Raised -= HandleRaised; }

    void HandleRaised()
    {
        // TODO: 예전엔 colors 배열이 이 스크립트 안에 있었지만, 이제는 settings 파일에 있어요.
        //       아래 두 줄을 settings의 색 목록을 쓰도록 고쳐 보세요.
        //       힌트: StudioSettings.cs에서 "밖에서 읽을 수 있는" 이름이 무엇인지 보세요.
        index = (index + 1) % settings.NoseColors.Length;
        cachedRenderer.material.color = settings.NoseColors[index];

        Debug.Log($"[ColorOnPress] {index}번째 색", this);
    }
}
