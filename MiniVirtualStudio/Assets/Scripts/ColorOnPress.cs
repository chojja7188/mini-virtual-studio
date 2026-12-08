using UnityEngine;

// 구독하는 쪽: 이벤트가 오면 자기 색을 바꾼다.
public class ColorOnPress : MonoBehaviour
{
    [SerializeField] SpaceKeyPublisher publisher;   // Inspector에서 발행자를 연결
    [SerializeField] Color[] colors = { Color.red, Color.green, Color.blue, Color.yellow };

    Renderer cachedRenderer;

    void Awake()
    {
        // GetComponent는 한 번만 해서 저장해 둔다 (매번 찾지 않기)
        cachedRenderer = GetComponent<Renderer>();
    }

    // 켜질 때 구독, 꺼질 때 해제 (짝을 맞춘다)
    void OnEnable()  { if (publisher != null) publisher.Pressed += HandlePressed; }
    void OnDisable() { if (publisher != null) publisher.Pressed -= HandlePressed; }

    void HandlePressed(int count)
    {
        cachedRenderer.material.color = colors[count % colors.Length];
        Debug.Log($"[ColorOnPress] {count}번째 눌림", this);
    }
}
