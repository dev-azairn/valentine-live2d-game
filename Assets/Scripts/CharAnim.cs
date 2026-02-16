using Live2D.Cubism.Framework.Expression;
using UnityEngine;

public class CharAnim : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private Animator animator;
    private GameObject character;
    private CubismExpressionController expressionController;
    private bool isBlush;
    void Start()
    {
        animator = GetComponent<Animator>();
        expressionController = GetComponent<CubismExpressionController>();
    }

    // Update is called once per frame
    public void characterMotion()
    {
        animator.SetTrigger("moveTrigger");
        Debug.Log("Animate!!!");
    }

    public void SetBlush(bool blush)
    { 
        isBlush = blush;
    }

    public void Blush()
    { 
        expressionController.CurrentExpressionIndex = 4;
        isBlush = true;
    }

    public void Normal()
    { 
        if (!isBlush)
            expressionController.CurrentExpressionIndex = 1;
    }

    public void Smile()
    {
        if (!isBlush)
            expressionController.CurrentExpressionIndex = 5;
    }

    public void Surprised()
    {
        if (!isBlush)
            expressionController.CurrentExpressionIndex = 6;
    }
}
