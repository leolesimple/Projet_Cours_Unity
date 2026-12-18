using TMPro;
using UnityEngine;

public class TimerController : MonoBehaviour
{
    [SerializeField] private float m_StartTime = 60f;
    [SerializeField] private TextMeshProUGUI m_Text;

    private float m_Remaining;
    private bool m_Paused;

    private void Start()
    {
        m_Remaining = m_StartTime;
        Refresh();
    }

    private void Update()
    {
        if (m_Paused || m_Remaining <= 0f) return;

        m_Remaining = Mathf.Max(0f, m_Remaining - Time.deltaTime);
        Refresh();
    }

    // Affiche le temps restant au format mm:ss
    private void Refresh()
    {
        int total = Mathf.CeilToInt(m_Remaining);
        m_Text.text = $"{total / 60:00}:{total % 60:00}";
    }

    public void Pause() => m_Paused = true;
    public void Resume() => m_Paused = false;
    public void Toggle() => m_Paused = !m_Paused;
}
