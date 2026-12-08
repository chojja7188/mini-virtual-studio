using UnityEngine;

// 스튜디오 설정 파일. 여기 값만 바꾸면 코드 수정 없이 동작이 바뀐다.
// Project 창 오른쪽 클릭 → Create → Studio → Studio Settings 로 만든다.
// 주의: Play 중에 이 파일 값을 바꾸면 정지해도 되돌아가지 않는다 (씬이 아니라 파일이라서).
[CreateAssetMenu(menuName = "Studio/Studio Settings")]
public class StudioSettings : ScriptableObject
{
    [SerializeField] Color[] noseColors = { Color.red, Color.green, Color.blue, Color.yellow };
    [SerializeField] float orbitDegreesPerSecond = 90f;

    // 밖에서는 읽기만 (property, 8번에서 배운 것)
    public Color[] NoseColors => noseColors;
    public float OrbitDegreesPerSecond => orbitDegreesPerSecond;
}
