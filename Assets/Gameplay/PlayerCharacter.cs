using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerCharacter : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public int playerIndex;
    public CharacterUI CharacterUI;
    public float maxHealth = 1;
    public float maxPower = 1;
    public int currentLives = 1;
    public float currentHealth = 1;
    public float currentPower = 1;
    public bool isDead = false;
    public BoxCollider2D attackHitbox;
    public Animator Animator;
    private bool isCharacterFacingRight = false;

    public float XVelocity = 0;
    public float XVelocityDelta = 0;
    public float YVelocity = 0;


    public float stunTick = -1f;
    public float endlagTick = -1f;
    public bool isGrounded = false;

    private CharacterController characterController;



    public GameManager GameManager;

    void Start()
    {
        characterController = GetComponent<CharacterController>();
    }

    // Update is called once per frame
    void Update()
    {
        float XInput = 0;
        if (playerIndex == 0)
        {
            if (Input.GetKeyDown(KeyCode.W))
            {
                Jump();
            }
            if (Input.GetKey(KeyCode.A))
            {
                XInput = XInput - 1;
            }
            if (Input.GetKey(KeyCode.D))
            {
                XInput = XInput + 1;
            }
            if (Input.GetKeyDown(KeyCode.X))
            {
                Attack();
            }
            if (Input.GetKeyDown(KeyCode.C))
            {
                Skill();
            }
        }
        else
        {
            if (Input.GetKey(KeyCode.UpArrow))
            {
                Jump();
            }
            if (Input.GetKey(KeyCode.LeftArrow))
            {
                XInput = XInput - 1;
            }
            if (Input.GetKey(KeyCode.RightArrow))
            {
                XInput = XInput + 1;
            }
            if (Input.GetKeyDown(KeyCode.J))
            {
                Attack();
            }
            if (Input.GetKeyDown(KeyCode.K))
            {
                Skill();
            }
        }
        WalkFeed(XInput);
    }
    public void SetFacingRight(bool isFacingRight)
    {
        if (isFacingRight == true)
        {
            transform.rotation = Quaternion.Euler(0f, 0, 0f);
            isCharacterFacingRight = true;
        }
        else
        {
            transform.rotation = Quaternion.Euler(0f, 180f, 0f);
            isCharacterFacingRight = false;
        }
    }
    private bool canMove()
    {
        return (GameManager.canMove && isStunned() == false && isEndlagged() == false);
    }
    private bool canAttack()
    {
        return (GameManager.canHit && canMove() == true);
    }
    private bool isStunned()
    {
        return (Time.time < stunTick || isDead == true);
    }
    private bool isEndlagged()
    {
        return (Time.time < endlagTick);
    }
    private void Jump()
    {
        if (canMove() == false || isGrounded == false)
        {
            return;
        }
        YVelocity = GameManager.jumpPower;
    }
    private void WalkFeed(float XValue)
    {
        if (canMove() == false)
        {
            XValue = 0;
        }
        YVelocity = YVelocity - (GameManager.gravityAcceleration * Time.deltaTime);
        YVelocity = Mathf.Max(YVelocity, -GameManager.MaxgravityForce);
        XValue = XValue * GameManager.moveSpeed;

        float leftBoundary = -(GameManager.mapSize / 2);
        float rightBoundary = (GameManager.mapSize / 2);
        XVelocity = GetAxisInterpolation(XVelocity, XValue, ref XVelocityDelta);
        if (transform.position.y <= GameManager.floorHeight)
        {
            isGrounded = true;
            if (YVelocity < 0)
            {
                YVelocity = 0;
            }
            transform.position = new Vector3(transform.position.x, GameManager.floorHeight, transform.position.z);
        }
        else
        {
            isGrounded = false;
        }
        if (transform.position.x <= leftBoundary)
        {
            transform.position = new Vector3(leftBoundary, transform.position.y, transform.position.z);
            if (XVelocity < 0)
            {
                XVelocity = -XVelocity;
                XVelocityDelta = 0;
            }
        }
        if (transform.position.x >= rightBoundary)
        {
            transform.position = new Vector3(rightBoundary, transform.position.y, transform.position.z);
            if (XVelocity > 0)
            {
                XVelocity = -XVelocity;
                XVelocityDelta = 0;
            }
        }
        Animator.SetBool("Air", !isGrounded);
        bool isMoving = (Mathf.Abs(XValue) > 0.05);
        Animator.SetBool("Moving", isMoving);


        characterController.Move((Vector3.right * Time.deltaTime * XVelocity) + (Vector3.up * YVelocity)*Time.deltaTime);
    }
    private void Attack()
    {
        if (canAttack() == false)
        {
            return;
        }
        StartCoroutine(AttackStart());
    }
    private void Skill()
    {
        if (canAttack() == false || currentPower != maxPower)
        {
            return;
        }
        GameManager.SetPower(playerIndex, 0);
        StartCoroutine(SkillStart());
    }
    IEnumerator AttackStart()
    {
        GameManager.EndlagPlayer(playerIndex, GameManager.attackEndlag);
        Animator.SetTrigger("Attack");
        yield return new WaitForSeconds(GameManager.attackHitTime);
        bool didLand = PerformHitbox(GameManager.attackDamage, GameManager.attackStun, GameManager.attackKnockback);
        if (didLand == true)
        {
            GameManager.SetPower(playerIndex, currentPower + GameManager.attackEnergyGain);
            GameManager.setShake(GameManager.baseAttackShake);
        }
    }
    IEnumerator SkillStart()
    {
        GameManager.EndlagPlayer(playerIndex, GameManager.skillEndlag);
        Animator.SetTrigger("Special");
        yield return new WaitForSeconds(GameManager.skillHitTime);
        for (int i = 0; i < GameManager.numBarrageHits; i++)
        {
            bool didLandd = PerformHitbox(GameManager.barrageDamage, GameManager.barrageStun, GameManager.barrageKnockback);
            if (didLandd == true)
            {
                GameManager.setShake(GameManager.barrageShake);
            }
            yield return new WaitForSeconds(GameManager.barrageIntervals);
        }
        bool didLand = PerformHitbox(GameManager.attackDamage, GameManager.ultStun, GameManager.ultKnockback);
        if (didLand == true)
        {
            GameManager.setShake(GameManager.ultimateAttackShake);
        }
    }
    public bool PerformHitbox(float theDamage, float theStun, Vector2 knockbackDirection)
    {
        float directionMult = 1;
        if (isCharacterFacingRight == false)
        {
            directionMult = -1;
        }
        Vector3 scanPoint = transform.position + (Vector3.right * directionMult * GameManager.attackOffset);
        bool didLand = false;
        for (int i = 0; i <= 1; i++)
        {
            if (i != playerIndex)
            {
                GameObject enemyObject = GameManager.playerCharacterList[i];
                PlayerCharacter EnemyPlayerCharacter = enemyObject.GetComponent<PlayerCharacter>();
                Transform enemyTransform = enemyObject.transform;
                if (Vector3.Distance(scanPoint, enemyTransform.position) <= GameManager.attackSize)
                {
                    didLand = true;
                    GameManager.StunPlayer(i, theStun);
                    GameManager.DamagePlayer(i, theDamage);
                    EnemyPlayerCharacter.XVelocity = EnemyPlayerCharacter.XVelocity + (knockbackDirection.x * directionMult);
                    EnemyPlayerCharacter.YVelocity = EnemyPlayerCharacter.YVelocity + (knockbackDirection.y);
                }
            }
        }
        return didLand;
    }
    private float GetAxisInterpolation(float currentValue, float wantedValue, ref float currentDelta)
    {
        return Mathf.SmoothDamp(currentValue, wantedValue, ref currentDelta,GameManager.XTurnSpeed);
    }
}
