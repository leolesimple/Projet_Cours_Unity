using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RoleController : MonoBehaviour, IPointerExitHandler
{
    [SerializeField] private Image m_Background;
    [SerializeField] private Image m_IconImage;
    [SerializeField] private TextMeshProUGUI m_NameText;
    [SerializeField] private TextMeshProUGUI m_DescriptionText;
    [SerializeField] private TextMeshProUGUI m_TagsText;
    [SerializeField] private Slider m_PowerSlider;

    private static readonly Color Ink = new Color(0.075f, 0.188f, 0.188f);

    public void Setup(Role role)
    {
        m_Background.color = role.m_Color;
        m_NameText.text = role.m_RoleName;
        m_NameText.color = role.m_Color.grayscale > 0.35f ? Ink : Color.white;

        m_IconImage.sprite = role.m_Icon;
        m_IconImage.enabled = role.m_Icon != null;

        m_DescriptionText.text = role.m_Description;
        m_TagsText.text = role.m_Tags;

        m_PowerSlider.maxValue = 10;
        m_PowerSlider.value = role.m_Power;
    }

    public void OnPointerExit(PointerEventData data)
    {
        EventSystem.current.SetSelectedGameObject(null);
    }
}
