using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameManager : MonoBehaviour
{
    public int maxLives = 3;
    public float maxHealth = 100;
    public float maxPower = 100;
    public float startPower = 0;

    public int roundNumber = 0;
    public bool canMove = false;
    public bool canHit = false;

    public float spawnHeight = 0;
    public float spawnDistance = 0;


    public GameObject RoundIntroObject;
    public TMP_Text RoundIntroSmallText;
    public TMP_Text RoundIntroBigText;


    public GameObject WinTextObject;
    public TMP_Text WinText;
    public Image WinSquare;


    public GameObject FinaleTextObject;
    public TMP_Text FinaleSmallText;


    public Color blueTextColor = new Color(0, 0.67f, 1);
    public Color blueSquareColor = new Color(0, 0.368f, 1);
    public Color redTextColor = new Color(1, 0, 0.262f);
    public Color redSquareColor = new Color(1, 0, 0);

    public SceneLoader SceneLoader;

    Animator Animator;

    public float moveSpeed = 5;
    public float XTurnSpeed = 0.6f;
    public float jumpPower = 20;
    public float MaxgravityForce = 2f;
    public float gravityAcceleration = 2f;
    public float floorHeight = -3f;
    public float mapSize = 30;
    public float distanceNeededToTurnAround = 2f;

    public float attackEnergyGain = 4f;
    public float attackEndlag = 1f;
    public float attackHitTime = 0.5f;
    public float skillEndlag = 1f;
    public float skillHitTime = 0.5f;
    public float attackDamage = 5f;
    public float attackStun = 0.5f;
    public float barrageDamage = 4f;
    public float barrageStun = 0.8f;
    public float ultDamage = 7f;
    public float ultStun = 1f;
    public float barrageIntervals = 0.3f;
    public int numBarrageHits = 5;

    public float attackSize = 2;
    public float attackOffset = 1;

    public Vector2 attackKnockback = new Vector2(1, 1);
    public Vector2 barrageKnockback = new Vector2(1, 1);
    public Vector2 ultKnockback = new Vector2(1, 1);

    public GameObject cameraObject;
    public float cameraLerpSpeed = 0.3f;
    public float cameraSizeLerpSpeed = 0.6f;
    public GameObject cameraHolder;
    public float cameraShakeDuration = 0.4f;

    public float baseAttackShake = 1f;
    public float barrageShake = 1f;
    public float ultimateAttackShake = 1f;

    public int testValue1 = 0;
    private int testValue2 = 0;

    private List<string> numbersToText = new List<string>();
    private List<string> playersToText = new List<string>();
    public List<GameObject> playerCharacterList = new List<GameObject>();
    private Vector3 cameraDelta;
    private float cameraSizeDelta;
    private float cameraShakeAmount;
    private float cameraShakeAmountDelta;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        FillLists();
        ResetMatch(true);
        RoundIntroObject.SetActive(true);
        WinTextObject.SetActive(true);
        FinaleTextObject.SetActive(true);
    }
    void FillLists()
    {
        numbersToText.Add("Zero");
        numbersToText.Add("One");
        numbersToText.Add("Two");
        numbersToText.Add("Three");
        numbersToText.Add("Four");
        numbersToText.Add("Five");
        numbersToText.Add("Six");
        numbersToText.Add("Seven");
        numbersToText.Add("Eight");
        numbersToText.Add("Nine");
        numbersToText.Add("Ten");
        numbersToText.Add("Eleven");
        numbersToText.Add("Twelve");
        playersToText.Add("Blue");
        playersToText.Add("Red");
    }

    PlayerCharacter GetPlayerByIndex(int theIndex)
    {
        PlayerCharacter thisPlayer = playerCharacterList[theIndex].GetComponent<PlayerCharacter>();
        return thisPlayer;
    }
    void ResetMatch(bool fullReset)
    {
        canMove = false;
        canHit = false;
        if (fullReset == true)
        {
            roundNumber = 0;
        }
        roundNumber = roundNumber + 1;
        int numPlayers = playerCharacterList.Count;
        for (int i = 0; i < numPlayers; i++)
        {
            PlayerCharacter thisPlayer = GetPlayerByIndex(i);
            thisPlayer.currentHealth = maxHealth;
            if (fullReset == true)
            {
                thisPlayer.currentLives = maxLives;
                thisPlayer.currentPower = startPower;
            }
            thisPlayer.maxHealth = maxHealth;
            thisPlayer.maxPower = maxPower;
            thisPlayer.stunTick = -1f;
            thisPlayer.endlagTick = -1f;
            if (thisPlayer.isDead == true)
            {
                //thisPlayer.CharacterUI.RespawnUI();
            }
            thisPlayer.isDead = false;
            float thisMultiple = -1f;
            if (i == 1)
            {
                thisMultiple = 1f;
                thisPlayer.SetFacingRight(false);
            }
            else
            {
                thisPlayer.SetFacingRight(true);
            }
            thisPlayer.Animator.Play("Idle");
            Debug.Log("Respawned?");
            thisPlayer.transform.position = Vector3.zero + (Vector3.up * spawnHeight) + (Vector3.right * thisMultiple * (spawnDistance / 2));
            thisPlayer.Animator.SetBool("Death", false);
        }
        StartRound();
    }
    void StartRound()
    {
        StartCoroutine(PlayRoundStartAnimation());
    }
    void RoundEnded(bool redWon)
    {
        canMove = false;
        canHit = false;
        bool gameOver = false;
        PlayerCharacter bluePlayer = GetPlayerByIndex(0);
        PlayerCharacter redPlayer = GetPlayerByIndex(1);
        if (redWon == true)
        {
            TakeLife(0);
            if (bluePlayer.currentLives <= 0)
            {
                gameOver = true;
            }
        }
        else
        {
            TakeLife(1);
            if (redPlayer.currentLives <= 0)
            {
                gameOver = true;
            }
        }
        StartCoroutine(PlayRoundEndAnimation(redWon,gameOver));
    }
    IEnumerator PlayRoundEndAnimation(bool redWon, bool gameOver)
    {
        if (gameOver == true)
        {
            PlayerCharacter bluePlayer = GetPlayerByIndex(0);
            PlayerCharacter redPlayer = GetPlayerByIndex(1);
            if (redWon != true)
            {
                redPlayer.CharacterUI.AnimateDefeated();
            }
            else
            {
                bluePlayer.CharacterUI.AnimateDefeated();
            }
        }
        int winnerIndex = 0;
        Color textColor = blueTextColor;
        Color squareColor = blueSquareColor;
        if (redWon == true)
        {
            winnerIndex = 1;
            textColor = redTextColor;
            squareColor = redSquareColor;
        }
        WinText.text = playersToText[winnerIndex];
        WinText.color = textColor;
        WinSquare.color = squareColor;
        WinTextObject.GetComponent<Animator>().SetTrigger("Trigger");

        yield return new WaitForSeconds(2.5f);
        if (gameOver != true)
        {
            ResetMatch(false);
        }
        else
        {
            FinaleSmallText.color = textColor;
            FinaleSmallText.text = playersToText[winnerIndex] + " Triumps!";
            FinaleTextObject.GetComponent<Animator>().SetTrigger("Trigger");
            yield return new WaitForSeconds(1.5f);
            SceneLoader.returnToTitle();
        }
    }
    IEnumerator PlayRoundStartAnimation()
    {

        int highestIndex = numbersToText.Count;
        string roundName = "Round ";
        if (roundNumber > highestIndex)
        {
            roundName = roundName + "...";
        }
        else
        {
            roundName = roundName + numbersToText[roundNumber];
        }
        RoundIntroSmallText.text = roundName;
        RoundIntroBigText.text = roundName;
        RoundIntroObject.GetComponent<Animator>().SetTrigger("PlayIntro");
        yield return new WaitForSeconds(2.5f);
        canMove = true;
        canHit = true;
    }

    public void DamagePlayer(int playerIndex, float numDamage)
    {
        if (canHit == true)
        {
            PlayerCharacter thatPlayer = GetPlayerByIndex(playerIndex);
            if (thatPlayer.isDead == false)
            {
                float theirHealth = thatPlayer.currentHealth;
                float newHealth = theirHealth - numDamage;
                bool roundOver = false;
                bool redWon = false;
                if (newHealth <= 0)
                {
                    newHealth = 0;
                    thatPlayer.isDead = true;
                    roundOver = true;
                    if (thatPlayer.playerIndex == 1)
                    {
                        redWon = false;
                    }
                    else
                    {
                        redWon = true;
                    }
                }
                else
                {
                    redWon = true;
                }
                thatPlayer.CharacterUI.AnimateDamage();
                thatPlayer.currentHealth = newHealth;
                if (roundOver == true)
                {
                    RoundEnded(redWon);
                    thatPlayer.Animator.Play("Dead");
                }
            }
        }
    }
    public void StunPlayer(int playerIndex, float stunDuration)
    {
        if (canHit == true)
        {
            PlayerCharacter thatPlayer = GetPlayerByIndex(playerIndex);
            thatPlayer.stunTick = Mathf.Max(thatPlayer.stunTick, Time.time + stunDuration);
            thatPlayer.Animator.SetTrigger("Stun");
        }
    }
    public void EndlagPlayer(int playerIndex, float stunDuration)
    {
        if (canHit == true)
        {
            PlayerCharacter thatPlayer = GetPlayerByIndex(playerIndex);
            thatPlayer.endlagTick = Mathf.Max(thatPlayer.endlagTick, Time.time + stunDuration);
        }
    }
    public void SetPower(int playerIndex,float newPower)
    {
        PlayerCharacter thatPlayer = GetPlayerByIndex(playerIndex);
        thatPlayer.currentPower = Mathf.Clamp(newPower,0,maxPower);
    }
    public void TakeLife(int playerIndex)
    {
        PlayerCharacter thatPlayer = GetPlayerByIndex(playerIndex);
        if (thatPlayer.currentLives > 0)
        {
            thatPlayer.currentLives = thatPlayer.currentLives - 1;
        }
    }

    // Update is called once per frame
    void Update()
    {
        if (testValue1 != testValue2)
        {
            testValue2 = testValue1;
            DamagePlayer(1, 20);
        }
        PlayerCharacter bluePlayer = GetPlayerByIndex(0);
        PlayerCharacter redPlayer = GetPlayerByIndex(1);
        float theDifference = bluePlayer.transform.position.x - redPlayer.transform.position.x;
        if (Mathf.Abs(theDifference)> distanceNeededToTurnAround)
        {
            if (bluePlayer.transform.position.x < redPlayer.transform.position.x)
            {
                bluePlayer.SetFacingRight(true);
                redPlayer.SetFacingRight(false);
            }
            else
            {
                bluePlayer.SetFacingRight(false);
                redPlayer.SetFacingRight(true);
            }
        }

        float theDistance = Vector3.Distance(bluePlayer.transform.position, redPlayer.transform.position);
        float feedMinDistance = 3;
        float feedMaxDistance = 20;
        float cameraStartMinSize = 4;
        float cameraEndMaxSize = 12;
        float thePercent = (Mathf.Clamp(theDistance, feedMinDistance, feedMaxDistance) - feedMinDistance) / (feedMaxDistance - feedMinDistance);
        Vector3 middlePoint = Vector3.Lerp(bluePlayer.transform.position, redPlayer.transform.position, 0.5f);
        Vector3 wantedPosition = new Vector3(middlePoint.x, middlePoint.y, -10);
        float wantedCameraSize = Mathf.Lerp(cameraStartMinSize, cameraEndMaxSize, thePercent);
        cameraShakeAmount = Mathf.SmoothDamp(cameraShakeAmount, 0, ref cameraShakeAmountDelta, cameraShakeDuration);
        cameraObject.transform.localPosition = Vector3.SmoothDamp(cameraObject.transform.localPosition, wantedPosition, ref cameraDelta, cameraLerpSpeed);
        Camera cameraComp = cameraObject.GetComponent<Camera>();
        cameraComp.orthographicSize = Mathf.SmoothDamp(cameraComp.orthographicSize, wantedCameraSize,ref cameraSizeDelta, cameraSizeLerpSpeed,99999);
        cameraHolder.transform.position = Vector3.zero + ((Vector3.up * 0.6f * getNoise()) + (Vector3.right * 1f * getNoise())) * cameraShakeAmount;
    }
    float getNoise()
    {
        return Random.Range(-0.5f, 0.5f);
    }
    public void setShake(float theAmount)
    {
        cameraShakeAmount = theAmount;
    }
}
