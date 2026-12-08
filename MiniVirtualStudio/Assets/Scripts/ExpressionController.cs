using System;
using UnityEngine;
using UniVRM10;

// 받는 쪽: 채널마다 표정 하나를 짝지어 두고, 방송이 오면 그 표정으로 바꾼다.
// VRM 아바타(Vrm10Instance가 붙은 오브젝트)에 붙인다.
public class ExpressionController : MonoBehaviour
{
    // "이 채널이 오면 이 표정" 한 쌍. [Serializable]이라 Inspector에 목록으로 보인다.
    [Serializable]
    struct Binding
    {
        public CommandChannel channel;
        public ExpressionPreset preset;
    }

    [SerializeField] Binding[] bindings;

    Vrm10Instance vrm;
    Action[] handlers;   // 구독한 함수들을 기억해 둔다 (해제할 때 같은 걸 빼야 하니까)

    void Awake()
    {
        vrm = GetComponent<Vrm10Instance>();
    }

    void OnEnable()
    {
        handlers = new Action[bindings.Length];
        for (int i = 0; i < bindings.Length; i++)
        {
            ExpressionPreset preset = bindings[i].preset;   // 이 줄이 있어야 각 핸들러가 자기 표정을 기억한다
            handlers[i] = () => Show(preset);                // 람다 = Dart의 () => show(preset)
            bindings[i].channel.Raised += handlers[i];
        }
    }

    void OnDisable()
    {
        for (int i = 0; i < bindings.Length; i++)
        {
            bindings[i].channel.Raised -= handlers[i];
        }
    }

    void Show(ExpressionPreset target)
    {
        // TODO 1: bindings에 있는 모든 표정의 가중치를 0으로 (이전 표정 지우기)
        // TODO 2: target 표정의 가중치를 1로
        //
        // 쓰는 API:
        //   vrm.Runtime.Expression.SetWeight(키, 가중치);   // 가중치 0 = 꺼짐, 1 = 완전히 켜짐
        //   ExpressionKey.CreateFromPreset(preset)          // 표정 이름(preset) → 키
        // 힌트: 배열 순회는 foreach (var b in bindings) { ... b.preset ... }

        Debug.Log($"[Avatar] 표정: {target}", this);
    }
}
