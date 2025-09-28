using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneLoader : MonoBehaviour
{

    public Animator panelAnimator;
    public float transitionTime = 1f;
    public bool startsOpen = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        ChangePanels(startsOpen, true);
        if (startsOpen == false)
        {
            ChangePanels(true, false);
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void ChangeScene(int sceneIndex)
    {
        StartCoroutine(SwapCoroutine(sceneIndex));
    }
    IEnumerator SwapCoroutine(int sceneIndex)
    {
        ChangePanels(false, false);
        yield return new WaitForSeconds(transitionTime);
        SwapScene(sceneIndex);
    }
    private void SwapScene(int sceneIndex)
    {
        SceneManager.LoadScene(sceneIndex);
    }
    void ChangePanels(bool areOpen, bool isInstant)
    {
        if (isInstant == true)
        {
            if (areOpen == true)
            {
                panelAnimator.Play("PanelsOpen");
            }
            else
            {
                panelAnimator.Play("PanelsShut");
            }
        }
        else
        {
            if (areOpen == true)
            {
                panelAnimator.SetTrigger("Open");
            }
            else
            {
                panelAnimator.SetTrigger("Close");
            }
        }
    }
    public void startMatch()
    {
        ChangeScene(1);
    }
    public void returnToTitle()
    {
        ChangeScene(0);
    }
}
