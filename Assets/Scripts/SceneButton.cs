using UnityEngine;
using UnityEngine.SceneManagement;
public class SceneButton : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    private Score score;
    private void Start()
    {
        score = FindFirstObjectByType<Score>();
    }

    public void LoadSceneByName(string scene)
    {
        SceneManager.LoadScene(scene);
        if (scene == "MainScene")
        {
            score.ResetScore();
        }
    }
}
