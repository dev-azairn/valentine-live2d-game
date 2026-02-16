using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Timer : MonoBehaviour
{
    public int time = 180;
    public TextMeshProUGUI timeText;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        timeText.text = TimeSpan.FromSeconds(time).ToString(@"mm\:ss");
        InvokeRepeating(nameof(Timing), 1f, 1f);
    }

    // Update is called once per frame
    void Timing()
    {
        time--;
        timeText.text = TimeSpan.FromSeconds(time).ToString(@"mm\:ss");
        if (time <= 0)
        {
            SceneManager.LoadScene("Result");
        }
    }
}
