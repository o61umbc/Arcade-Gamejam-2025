using UnityEngine;
using UnityEngine.UI;

public class TitleButton : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public Animator spriteAnimator;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void SelectButton(bool currentlySelected)
    {
        spriteAnimator.SetBool("Selected", currentlySelected);
    }
    public void ClickButton()
    {

    }
}
