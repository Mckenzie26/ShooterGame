using UnityEngine;
using System;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    public float survivalTime = 0f;
    public int killCount = 0;

    public event Action OnKillCountChanged;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Update()
    {
        survivalTime += Time.deltaTime;
    }

    public void RegisterKill()
    {
        killCount++;
        OnKillCountChanged?.Invoke();

        if (killCount >= 15)
        {
            SceneManager.LoadScene("Start_Screen");
        }
    }
}