using UnityEngine;
using TMPro;

public class KillCounterUI : MonoBehaviour
{
    [SerializeField] private TMPro.TextMeshProUGUI killText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameManager.Instance.OnKillCountChanged += UpdateKills;
        UpdateKills();
    }

    // Update is called once per frame
    public void UpdateKills()
    {
        killText.text = GameManager.Instance.killCount.ToString();
    }
}
