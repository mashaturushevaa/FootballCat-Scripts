using UnityEngine;

public class Ball : MonoBehaviour
{
    private Rigidbody2D rb;
    public Transform owner; 
    private float cooldownTimer = 0f; 
    
    // Хто останній торкнувся (для захисту від автоголів)
    public string lastTeamTouched = ""; 
    public PlayerSwitcher playerSwitcher; 

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.drag = 1.0f; 
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        if (playerSwitcher == null)
            playerSwitcher = FindObjectOfType<PlayerSwitcher>();
    }

    void Update()
    {
        if (cooldownTimer > 0) cooldownTimer -= Time.deltaTime;

        if (owner != null)
        {
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0f;
            transform.position = owner.position + new Vector3(0, -0.4f, 0); 
            
            if (!owner.gameObject.activeInHierarchy) Detach();
        }
        else
        {
            CheckForCatch();
        }
    }

    void CheckForCatch()
    {
        if (cooldownTimer > 0) return;

        Collider2D[] nearby = Physics2D.OverlapCircleAll(transform.position, 1.5f);
        
        foreach (var col in nearby)
        {
            if (col.CompareTag("Player"))
            {
                PlayerController pc = col.GetComponent<PlayerController>();
                if (pc != null)
                {
                    float distance = Vector2.Distance(transform.position, col.transform.position);

                    if (pc.role == PlayerRole.Goalkeeper)
                    {
                        if (distance <= 0.8f) TryToCatch(col.transform, pc);
                    }
                    else if (!pc.isAI)
                    {
                        if (distance <= 0.6f) TryToCatch(col.transform, pc);
                    }
                }
            }
        }
    }

    // головна логіка промахів та голів
    public void TryToCatch(Transform playerTransform, PlayerController pc)
    {
        if (cooldownTimer > 0 || owner != null) return;

        // Якщо це бот-воротар
        if (pc.role == PlayerRole.Goalkeeper && pc.isAI)
        {
            // перевірка на швидкість 
            // Воротар може помилитися тільки якщо м'яч сильно летить (швидкість > 3).
            // Якщо м'яч лежить у кутку або ледве котиться, він ігнорує ці правила і бере його!
            if (rb.velocity.magnitude > 3.0f) 
            {
                float yDifference = Mathf.Abs(transform.position.y - playerTransform.position.y);
                
                if (yDifference > 0.45f || rb.velocity.magnitude > 9.5f) 
                {
                    cooldownTimer = 0.3f; 
                    return; 
                }
            }
        }

        // Якщо м'яч повільний АБО це не удар в кут хапаємо
        Attach(playerTransform);
    }

    public void Attach(Transform player)
    {
        if (cooldownTimer > 0 || owner != null) return;
        
        owner = player;
        rb.isKinematic = true; 
        rb.velocity = Vector2.zero;

        PlayerController pc = player.GetComponent<PlayerController>();
        if (pc != null)
        {
            lastTeamTouched = pc.teamTag;
        }
    }

    public void Detach()
    {
        owner = null;
        rb.isKinematic = false; 
    }

    public void Kick(Vector2 dir, float force)
    {
        Detach(); 
        rb.AddForce(dir * force, ForceMode2D.Impulse);
        cooldownTimer = 0.2f; 
        
        if (AudioManager.Instance != null) AudioManager.Instance.PlayKickSound();
    }

    public void Pass(Transform target, float force)
    {
        Detach();
        Vector2 dir = (target.position - transform.position).normalized;
        rb.AddForce(dir * force, ForceMode2D.Impulse);
        cooldownTimer = 0.2f; 
        
        if (AudioManager.Instance != null) AudioManager.Instance.PlayKickSound();
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("Player")) 
        {
            PlayerController pc = collision.collider.GetComponent<PlayerController>();
            if (pc != null) TryToCatch(collision.collider.transform, pc);
        }
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player")) 
        {
            PlayerController pc = collision.GetComponent<PlayerController>();
            if (pc != null) TryToCatch(collision.transform, pc);
        }
    }
}
