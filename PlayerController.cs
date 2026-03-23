using UnityEngine;

using System.Collections.Generic;


public enum PlayerRole { Attacker, Defender, Goalkeeper }


public class PlayerController : MonoBehaviour

{

    [Header(" НАЛАШТУВАННЯ ")]

    public PlayerRole role;

    public string teamTag = "TeamA"; 

    public bool isAI = false;


    [Header("Характеристики")]

    public float speed = 5.0f;

    public float shotPower = 14f; 

    public float passPower = 9.5f; 

    

    // AI параметри

    public float shootDistance = 7.5f; 

    public float reactionDelay = 0.4f; 


    private float personalSpace = 1.3f; 


    private Rigidbody2D rb;

    private Ball ballScript;

    private Transform myGoal;

    private Transform opponentGoal;

    private Camera mainCamera; 

    

    //  ЗМІННІ ДЛЯ АНІМАЦІЇ 

    private Animator animator;

    private SpriteRenderer spriteRenderer;

    

    private float aiTimer = 0f;

    private float kickTimer = 0f;


    //  ЗМІННІ ДЛЯ ЗГЛАДЖУВАННЯ ПОВОРОТІВ 

    private float smoothedDirectionX = 0f;

    private float smoothingSpeed = 5.0f; 

    private float flipThreshold = 0.5f;  
    


    void Start()

    {

        rb = GetComponent<Rigidbody2D>();

        

        animator = GetComponent<Animator>();

        spriteRenderer = GetComponent<SpriteRenderer>();


        rb.gravityScale = 0;

        rb.freezeRotation = true;

        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous; 

        

        mainCamera = Camera.main;

        ballScript = FindObjectOfType<Ball>();

        AutoDetectGoals();

    }


    void Update()

    {

        if (kickTimer > 0) kickTimer -= Time.deltaTime;

        if (ballScript == null) ballScript = FindObjectOfType<Ball>();


        if (!isAI) ControlHuman();

    }


    void FixedUpdate()

    {

        if (isAI && ballScript != null) ControlAI();

    }


    //  ЛЮДИНА 

    void ControlHuman()

    {

        float x = Input.GetAxisRaw("Horizontal");

        float y = Input.GetAxisRaw("Vertical");

        rb.velocity = new UnityEngine.Vector2(x, y).normalized * speed;


        if (HasBall())

        {

            if (mainCamera != null)

            {

                Vector3 mousePos = mainCamera.ScreenToWorldPoint(Input.mousePosition);

                mousePos.z = 0;

                

                if (Input.GetKeyDown(KeyCode.Space))

                {

                    UnityEngine.Vector2 dir = (mousePos - transform.position).normalized;

                    ballScript.Kick(dir, shotPower);

                    kickTimer = 0.5f;

                }

            }

            

            if (Input.GetKeyDown(KeyCode.F))

            {

                Transform mate = FindBestTeammateForPass();

                if (mate != null) ballScript.Pass(mate, passPower);

            }

        }

    }


    //  ШТУЧНИЙ ІНТЕЛЕКТ 

    void ControlAI()

    {

        UnityEngine.Vector2 ballPos = ballScript.transform.position;


        if (HasBall())

        {

            rb.velocity = UnityEngine.Vector2.zero; 

            aiTimer -= Time.fixedDeltaTime;

            

            if (opponentGoal) 

                rb.velocity = (opponentGoal.position - transform.position).normalized * 2.0f;


            if (aiTimer <= 0)

            {

                AIDecideAction();

                aiTimer = reactionDelay; 

            }

        }

        else

        {

            AIMovement(ballPos);

        }

    }


    void AIDecideAction()

    {

        if (opponentGoal == null) return;

        float distToGoal = UnityEngine.Vector2.Distance(transform.position, opponentGoal.position);


        if (role == PlayerRole.Goalkeeper)

        {

            Transform teammate = FindBestTeammateForPass();

            

            if (teammate != null)

            {

                ballScript.Pass(teammate, passPower);

            }

            else

            {

                UnityEngine.Vector2 center = UnityEngine.Vector2.zero;

                UnityEngine.Vector2 dir = (center - (UnityEngine.Vector2)transform.position).normalized;

                ballScript.Kick(GetSafeDirection(dir), shotPower * 0.8f);

            }

            return;

        }
        

        Transform enemyGoalie = null;

        PlayerController[] allPlayers = FindObjectsOfType<PlayerController>();

        foreach(var p in allPlayers)

        {

            if (p.teamTag != this.teamTag && p.role == PlayerRole.Goalkeeper)

            {

                enemyGoalie = p.transform;

                break;

            }

        }


        float targetY = opponentGoal.position.y;

        

        if (enemyGoalie != null)

        {

            float goalieY = enemyGoalie.position.y;

            float goalY = opponentGoal.position.y;


            if (goalieY > goalY + 0.3f) 

            {

                targetY = goalY - Random.Range(0.6f, 1.2f);

            }

            else if (goalieY < goalY - 0.3f) 

            {

                targetY = goalY + Random.Range(0.6f, 1.2f);

            }

            else 

            {

                targetY = goalY + (Random.value > 0.5f ? Random.Range(0.6f, 1.1f) : Random.Range(-1.1f, -0.6f));

            }

        }

        else

        {

            targetY = opponentGoal.position.y + Random.Range(-0.8f, 0.8f);

        }


        targetY += Random.Range(-0.25f, 0.25f);


        UnityEngine.Vector2 targetPoint = new UnityEngine.Vector2(opponentGoal.position.x, targetY);

        UnityEngine.Vector2 toGoal = (targetPoint - (UnityEngine.Vector2)transform.position).normalized;

        UnityEngine.Vector2 safeDir = GetSafeDirection(toGoal);
        


        if (distToGoal <= shootDistance)

        {

            ballScript.Kick(safeDir.normalized, shotPower);

            return;

        }


        Transform bestMate = FindBestTeammateForPass();

        

        if (bestMate != null && Random.value < 0.35f)

        {

            ballScript.Pass(bestMate, passPower);

        }

        else

        {

            ballScript.Kick(safeDir, 6f); 

        }

    }


    void AIMovement(UnityEngine.Vector2 ballPos)

    {

        UnityEngine.Vector2 target = transform.position;


        if (role == PlayerRole.Goalkeeper)

        {

            if (myGoal != null)

            {

                float x = myGoal.position.x + (teamTag == "TeamA" ? 2.0f : -2.0f);

                float y = Mathf.Clamp(ballPos.y, -3.0f, 3.0f);

                target = new UnityEngine.Vector2(x, y);


                if (UnityEngine.Vector2.Distance(transform.position, ballPos) < 3.0f) target = ballPos;

            }

        }

        else

        {

             if (AmIClosestToBall()) 

             {

                 target = ballPos; 

             }

             else

             {

                 float dir = (teamTag == "TeamA") ? 1f : -1f;

                 if (role == PlayerRole.Defender)

                 {

                     target = new UnityEngine.Vector2(ballPos.x - (dir * 5.0f), ballPos.y * 0.5f);

                     if (teamTag == "TeamA" && target.x < -8) target.x = -8;

                     if (teamTag == "TeamB" && target.x > 8) target.x = 8;

                 }

                 else

                 {

                     target = new UnityEngine.Vector2(ballPos.x + (dir * 4.0f), (ballPos.y > 0) ? -2f : 2f);

                 }

             }

        }


        UnityEngine.Vector2 moveDirection = (target - (UnityEngine.Vector2)transform.position).normalized;

        

        UnityEngine.Vector2 separation = CalculateSeparation();

        UnityEngine.Vector2 finalDirection = (moveDirection + separation * 1.5f).normalized;


        float dist = UnityEngine.Vector2.Distance(transform.position, target);

        if (dist > 0.2f)

            rb.velocity = finalDirection * speed;

        else

            rb.velocity = UnityEngine.Vector2.zero;

    }


    UnityEngine.Vector2 GetSafeDirection(UnityEngine.Vector2 desiredDir)

    {

        float attackX = (teamTag == "TeamA") ? 1f : -1f;

        if (desiredDir.x * attackX < 0)

            return new UnityEngine.Vector2(attackX, Random.Range(-0.8f, 0.8f)).normalized;

        return desiredDir;

    }


    bool AmIClosestToBall()

    {

        float myDist = UnityEngine.Vector2.Distance(transform.position, ballScript.transform.position);

        foreach (var p in FindObjectsOfType<PlayerController>())

        {

            if (p != this && p.teamTag == teamTag && p.role != PlayerRole.Goalkeeper)

            {

                if (UnityEngine.Vector2.Distance(p.transform.position, ballScript.transform.position) < myDist - 0.2f) 

                    return false;

            }

        }

        return true;

    }


    UnityEngine.Vector2 CalculateSeparation()
    
    {

        UnityEngine.Vector2 separationForce = UnityEngine.Vector2.zero;

        PlayerController[] allPlayers = FindObjectsOfType<PlayerController>();
        foreach (var other in allPlayers)
        {
            if (other == this) continue; 
            float distance = UnityEngine.Vector2.Distance(transform.position, other.transform.position);


            if (distance < personalSpace)
            {

                UnityEngine.Vector2 pushDirection = transform.position - other.transform.position;

                separationForce += pushDirection.normalized / distance;

            }

        }

        return separationForce;

    }


    Transform FindBestTeammateForPass()

    {

        PlayerController[] all = FindObjectsOfType<PlayerController>();

        Transform bestCandidate = null;

        float minEnemyDist = float.MaxValue;


        float myDistToGoal = opponentGoal != null ? UnityEngine.Vector2.Distance(transform.position, opponentGoal.position) : float.MaxValue;


        foreach (var p in all)

        {

            if (p == this || p.teamTag != teamTag) continue;


            float distToEnemyGoal = UnityEngine.Vector2.Distance(p.transform.position, opponentGoal.position);

            

            if (distToEnemyGoal < minEnemyDist && distToEnemyGoal < (myDistToGoal - 1.0f))

            {

                minEnemyDist = distToEnemyGoal;

                bestCandidate = p.transform;

            }

        }

        return bestCandidate;

    }


    void AutoDetectGoals()

    {

        GameObject goalA = GameObject.Find("GoalA");

        GameObject goalB = GameObject.Find("GoalB");


        if (goalA != null && goalB != null)

        {

            if (teamTag == "TeamA") { myGoal = goalA.transform; opponentGoal = goalB.transform; }

            else { myGoal = goalB.transform; opponentGoal = goalA.transform; }

        }

    }


    private bool HasBall() => ballScript != null && ballScript.owner == transform;


    //  АНІМАЦІЯ ТА ВІЗУАЛ 

    void LateUpdate()

    {

        if (animator == null || spriteRenderer == null) return;


        bool isMoving = false;

        float directionX = 0f;


        if (!isAI)

        {

            directionX = Input.GetAxisRaw("Horizontal");

            float directionY = Input.GetAxisRaw("Vertical");

            isMoving = (Mathf.Abs(directionX) > 0.1f || Mathf.Abs(directionY) > 0.1f);

        }

        else

        {

            directionX = rb.velocity.x;

            isMoving = rb.velocity.magnitude > 0.1f;

        }


        animator.SetBool("isRunning", isMoving);


        //  ЗГЛАДЖУВАННЯ ШВИДКОСТІ (АНТИТРЯСКА) 

        smoothedDirectionX = Mathf.Lerp(smoothedDirectionX, directionX, smoothingSpeed * Time.deltaTime);


        float lookDirection = 0f;

        

        if (isMoving) 

        {

            lookDirection = smoothedDirectionX; 

        }

        else 

        {

            float targetX = (opponentGoal != null) ? opponentGoal.position.x : 0f;

            lookDirection = targetX - transform.position.x;

        }


        //  ВИКОРИСТОВУЄМО ПОРІГ ДЛЯ ПОВОРОТІВ (flipThreshold) 

        if (lookDirection > flipThreshold) 

        {

            if (teamTag == "TeamA") spriteRenderer.flipX = false; 

            else spriteRenderer.flipX = true;  

        }

        else if (lookDirection < -flipThreshold) 

        {

            if (teamTag == "TeamA") spriteRenderer.flipX = true;  

            else spriteRenderer.flipX = false; 

        }

    }

} 
