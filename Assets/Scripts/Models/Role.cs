using UnityEngine;

[CreateAssetMenu(fileName = "Role", menuName = "ScriptableObjects/Role", order = 1)]
public class Role : ScriptableObject
{
    public string m_RoleName = "Default";
    public Color m_Color = Color.magenta;
    public bool m_IsHidden = false;
    public Sprite m_Icon;

    [TextArea(2, 4)] public string m_Description;
    public string m_Tags;

    [Range(0, 10)] public int m_Power = 5;
}
