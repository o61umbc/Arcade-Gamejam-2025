using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.UI;


public class CharacterUI : MonoBehaviour
{
    public GameManager GameManager;
    public int characterIndex;

    private float healthInterpolation = 0f;
    private float powerInterpolation = 0f;
    private float healthChangeInterpolation = 0f;
    private float powerChangeInterpolation = 0f;
    private float healthInterpolationVelocity = 0f;
    private float powerInterpolationVelocity = 0f;
    private float healthChangeInterpolationVelocity = 0f;
    private float powerChangeInterpolationVelocity = 0f;

    [SerializeField]
    private int maxLives = 3;
    private int currentLives;
    public Image healthBar;
    public Image powerBar;
    public Image healthBarChange;
    public Image powerBarChange;
    public GameObject heartsHolder;
    public GameObject heartPrefab;
    public List<GameObject> heartPrefabList = new List<GameObject>();
    private Animator Animator;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Animator = GetComponent<Animator>();
        maxLives = GameManager.maxLives;
        currentLives = maxLives;



        for (int i = 0; i < maxLives; i++)
        {
            GameObject heartItem = Instantiate(heartPrefab, heartsHolder.transform);
            heartItem.name = "Life" + i;
            int heartDirectionMult = 1;
            if (characterIndex == 1)
            {
                heartDirectionMult = -1;
            }
            heartItem.transform.localPosition = heartItem.transform.localPosition + (transform.right * heartDirectionMult * 10 * i);
            heartPrefabList.Add(heartItem);
        }
        ActivateLife();
    }
    private void Update()
    {
        UpdateBars();
    }
    public void AnimateDamage()
    {
        Animator.SetTrigger("Attacked");
    }
    public void AnimateDefeated()
    {
        StartCoroutine(PlayDefeatFade());
    }
    IEnumerator PlayDefeatFade()
    {
        yield return new WaitForSeconds(0.1f);
        Animator.SetBool("Defeated", true);
    }
    public void RespawnUI()
    {
        Animator.SetTrigger("Respawn");
        Animator.Play("BarsAppear");
        Animator.SetBool("Defeated", false);
        /*
        for (int i = 0; i < maxLives; i++)
        {
            GameObject thisHeartPrefab = heartPrefabList[i];
            HeartHolder heartHolder = thisHeartPrefab.GetComponent<HeartHolder>();
            Animator heartAnimator = heartHolder.theHeart.GetComponent<Animator>();
            //heartAnimator.SetBool("Exploded", false);
            //heartAnimator.SetBool("Active", false);
            //heartAnimator.Play("HeartIdle");
        }
        */
        //currentLives = maxLives;
        ActivateLife();
    }
    public void ActivateLife()
    {
        if (currentLives > 0)
        {
            Animator highestHeartAnimator = GetHighestHeartAnimator();
            highestHeartAnimator.SetBool("Active", true);
        }
    }
    public void RemoveLife()
    {
        if (currentLives > 0)
        {
            Animator highestHeartAnimator = GetHighestHeartAnimator();
            highestHeartAnimator.SetBool("Exploded", true);
            ActivateLife();
        }
    }
    private Animator GetHighestHeartAnimator()
    {
        int highestLife = currentLives;
        GameObject highestObject = heartPrefabList[highestLife-1];
        HeartHolder heartHolder = highestObject.GetComponent<HeartHolder>();
        Animator heartAnimator = heartHolder.theHeart.GetComponent<Animator>();
        return heartAnimator;
    }
    private float GetBarInterpolation(float currentValue,ref float currentVelocity,float desiredValue, bool isChange)
    {
        float slowTime = 0.7f;
        float fastTime = 0.2f;
        float desiredTime = slowTime;

        if (isChange == false)
        {
            if (desiredValue >= currentValue)
            {
                //Is Increasing
                desiredTime = slowTime;
            }
            else
            {
                //Is Decreasing
                desiredTime = fastTime;
            }
        }
        else
        {
            if (desiredValue >= currentValue)
            {
                //Is Increasing
                desiredTime = fastTime;
            }
            else
            {
                //Is Decreasing
                desiredTime = slowTime;
            }
        }
        currentValue = Mathf.SmoothDamp(currentValue, desiredValue, ref currentVelocity, desiredTime);
        return currentValue;
    }
    private void UpdateBars()
    {
        PlayerCharacter currentPlayer = GameManager.playerCharacterList[characterIndex].GetComponent<PlayerCharacter>();
        float healthRatio = (currentPlayer.currentHealth / currentPlayer.maxHealth);
        float powerRatio = (currentPlayer.currentPower / currentPlayer.maxPower);

 
        if (currentPlayer.currentLives < currentLives)
        {
            RemoveLife();
            currentLives = currentPlayer.currentLives;
        }

        healthInterpolation = GetBarInterpolation(healthInterpolation, ref healthInterpolationVelocity, healthRatio, false);
        healthChangeInterpolation = GetBarInterpolation(healthChangeInterpolation, ref healthChangeInterpolationVelocity, healthRatio, true);
        float fixValue = 0.79f;
        powerInterpolation = GetBarInterpolation(powerInterpolation, ref powerInterpolationVelocity, powerRatio, false);
        powerChangeInterpolation = GetBarInterpolation(powerChangeInterpolation, ref powerChangeInterpolationVelocity, powerRatio, true);
        healthBar.fillAmount = healthInterpolation;
        powerBar.fillAmount = powerInterpolation* fixValue;
        healthBarChange.fillAmount = healthChangeInterpolation;
        powerBarChange.fillAmount = powerChangeInterpolation * fixValue;
    }
}
