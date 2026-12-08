using System;
using UnityEngine;

// 방송 채널. 씬 밖에 파일(에셋)로 존재해서, 보내는 쪽과 받는 쪽이 서로를 몰라도 된다.
// Project 창 오른쪽 클릭 → Create → Studio → Command Channel 로 만든다.
[CreateAssetMenu(menuName = "Studio/Command Channel")]
public class CommandChannel : ScriptableObject
{
    // 받는 쪽은 여기에 구독(+=)한다.
    public event Action Raised;

    // 보내는 쪽은 이걸 호출한다. public 메서드라서 UI 버튼의 On Click에서도 고를 수 있다.
    public void Raise()
    {
        Raised?.Invoke();
    }
}
