using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ButtonController : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI m_Title;

    [SerializeField]
    private Image m_Icon;

    [SerializeField]
    private string m_Text = "Button";

    [SerializeField]
    private Sprite m_Sprite;

    [SerializeField]
    private Color m_Color = Color.magenta;

    void Start()
    {
        m_Title.text = m_Text;
        m_Icon.sprite = m_Sprite;
    }

    // Change la couleur de l'icône (à brancher sur un événement du bouton)
    public void ChangeIconColor()
    {
        m_Icon.color = m_Color;
    }
}
