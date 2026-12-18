using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class RoleController : MonoBehaviour, IPointerExitHandler
{
    [SerializeField] private Image m_Background;
    [SerializeField] private TextMeshProUGUI m_NameText;
    [SerializeField] private TextMeshProUGUI m_TypeText;

    // Applique les données du rôle à l'UI
    public void Setup(Role role)
    {
        m_Background.color = role.m_Color;
        m_NameText.text = role.m_RoleName;
        m_TypeText.text = role.m_IsHidden ? "Hidden" : "Public";
    }

    // Désélectionne le bouton quand la souris le quitte
    public void OnPointerExit(PointerEventData data)
    {
        EventSystem.current.SetSelectedGameObject(null);
    }
}
