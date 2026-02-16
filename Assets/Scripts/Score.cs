using Live2D.Cubism.Framework.Expression;
using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class Score : MonoBehaviour
{
    public TextMeshProUGUI scoreText;
    public CharAnim character;
    public SpecialTimeBar SpecialTimeBar;

    public int maxGauge = 40;
    private readonly int animScore = 20;
    private int scoreGauge = 0;
    private static int score = 0;
    private Boolean specialMode = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UpdateScoreText();
        
    }

    public Boolean IsSpecialMode()
    { 
        return specialMode;
    }

    public void AddScore(int s)
    {
        if (s < 0)
        {
            if (!specialMode)
            {
                character.Surprised();
                StartCoroutine(BackToNormal(2f));
            }
            else s = 1;
        }
        score += s;
        UpdateScoreText();
        Animate();
    }

    public void AddGauge(int score)
    {
        if (specialMode) return;
        if (this.scoreGauge + score > maxGauge) this.scoreGauge = maxGauge;
        else if (this.scoreGauge + score < 0) this.scoreGauge = 0;
        else this.scoreGauge += score;
        SpecialTimeBar.UpdateUI(GetGaugePercent());
        if (scoreGauge >= maxGauge)
        {
            specialMode = true;
            character.Blush();
        }
        if (specialMode) StartCoroutine(GaugeDecrease());
    }

    public void ResetScore()
    { 
        score = 0;
    }

    public int GetScore()
    {
        return score;
    }

    public float GetGaugePercent()
    { 
        return (float) this.scoreGauge / maxGauge;
    }

    // Update is called once per frame
    void UpdateScoreText()
    {
        scoreText.text = string.Format("{0:0000}", score);
    }

    void Animate()
    {
        if (score % animScore == 0 && score != 0)
        {
            character.characterMotion();
            if (specialMode) return;
            character.Smile();
            StartCoroutine(BackToNormal(1f));
        }
    }

    IEnumerator BackToNormal(float delay)
    { 
        yield return new WaitForSeconds(delay);

        character.Normal();
    }

    IEnumerator GaugeDecrease()
    {
        yield return new WaitForSeconds(1);
        scoreGauge -= (int) (maxGauge * 0.1);
        SpecialTimeBar.UpdateUI(GetGaugePercent());

        if (scoreGauge <= 0)
        {
            specialMode = false;
            scoreGauge = 0;
            character.SetBlush(false);
            character.Normal();
        }
        else StartCoroutine(GaugeDecrease());
    }

}
