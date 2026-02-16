using System.Collections.Generic;
using UnityEngine;

public class MainScene : MonoBehaviour
{
    public float spawnRate = 0.5f;
    public List<GameObject> Gem;
    public GameObject VTuberChar;
    Camera Camera;

    Vector3 topRight;
    Vector3 bottomLeft;

    float top;
    float bottom;
    float left;
    float right;
    int time = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Camera = Camera.main;
        topRight = Camera.ViewportToWorldPoint(new Vector3(1, 1, Camera.nearClipPlane));
        bottomLeft = Camera.ViewportToWorldPoint(new Vector3(0, 0, Camera.nearClipPlane));

        top = topRight.y * 1.05f;
        bottom = bottomLeft.y * 0.95f;
        left = bottomLeft.x * 0.95f;
        right = topRight.x * 0.95f;

        InvokeRepeating(nameof(Spawn), 0, spawnRate);
    }

    private void Spawn()
    {
        if (Random.Range(0, 100) < 10 && time % 4 == 0)
            Instantiate(Gem[1], new Vector3(Random.Range(left, right), top), Quaternion.identity);
        else if (Random.Range(0, 100) < 25 && time % 2 == 0)
            Instantiate(Gem[2], new Vector3(Random.Range(left, right), top), Quaternion.identity);
        else 
            Instantiate(Gem[0], new Vector3(Random.Range(left, right), top), Quaternion.identity);
        time++;
        if (time % 10 == 0)
        { 
            spawnRate *= 0.9f;
        }
    }

    // Update is called once per frame

}
