using System;
using UnityEngine;
using UnityEngine.InputSystem;

public class Gem : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float speed = 1f;
    public int addingScore = 1;
    public int addingGaugeScore = 1;
    Camera Camera ;
    Vector3 topRight;
    Vector3 bottomLeft;

    float top;
    float bottom;
    float left;
    float right;

    private Score scoreManager;

    void Start()
    {
        Camera = Camera.main;
        topRight = Camera.ViewportToWorldPoint(new Vector3(1, 1, Camera.nearClipPlane));
        bottomLeft = Camera.ViewportToWorldPoint(new Vector3(0, 0, Camera.nearClipPlane));

        top = topRight.y;
        bottom = bottomLeft.y;
        left = bottomLeft.x;
        right = topRight.x;

        scoreManager = FindFirstObjectByType<Score>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.position -= new Vector3(0, speed * Time.deltaTime);
        
        if (transform.position.y <= bottom)
        { 
            Destroy(gameObject);
            Debug.Log("Gem Dissapear!!");
        }
    }

    private void OnMouseDown()
    {
        Destroy(gameObject);
        if (scoreManager != null)
        {
            if (scoreManager.IsSpecialMode() && addingScore > 0) scoreManager.AddScore(addingScore * 2);
            else scoreManager.AddScore(addingScore);
            scoreManager.AddGauge(addingGaugeScore);
        }
        Debug.Log("Game Collected!!!");
    }
}
