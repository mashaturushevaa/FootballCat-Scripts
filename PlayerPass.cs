using UnityEngine;

public class PlayerPass : MonoBehaviour
{
    public float maxKickForce = 15f; 
    public float passForce = 12f;     
    public Transform passTarget;     
    
    public GameObject passIndicatorPrefab; 
    public int maxPoints = 20;             
    public float maxLineLength = 8f;      

    private Ball currentBall;        
    private PlayerController playerController; 

    void Start()
    {
        playerController = GetComponent<PlayerController>(); 
    }

    private void Update()
    {
        if (playerController.isAI) return; 
        
        if (currentBall == null)
        {
            Ball b = FindObjectOfType<Ball>();
            
            if (b != null && Vector2.Distance(transform.position, b.transform.position) < 0.8f)
            {
                currentBall = b;
            }
        }

        if (currentBall != null)
        {
             if (Vector2.Distance(transform.position, currentBall.transform.position) > 1.0f)
             {
                 currentBall = null;
                 HidePassIndicator();
                 return;
             }
             // УДАР (SPACE)
            if (Input.GetKeyDown(KeyCode.Space))
            {
                Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
                Vector2 dir = (mousePos - (Vector2)transform.position).normalized;
                
                // Захист від автогола
                bool isSafe = true;
                if (playerController.teamTag == "TeamA" && dir.x < 0) isSafe = false;
                if (playerController.teamTag == "TeamB" && dir.x > 0) isSafe = false;

                if (isSafe)
                {
                    float dist = Vector2.Distance(transform.position, mousePos);
                    float force = Mathf.Clamp(dist, 0, maxKickForce);
                    currentBall.Kick(dir, force);  
                    currentBall = null;
                    HidePassIndicator(); 
                }
            }

            //  ПАС (F) 
            if (Input.GetKeyDown(KeyCode.F) && passTarget != null)
            {
                currentBall.Pass(passTarget, passForce);
                currentBall = null;
                HidePassIndicator();
            }

            if (currentBall != null) ShowPassIndicator();
        }
    }

    private void ShowPassIndicator()
    {
        Vector2 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 dir = (mousePos - (Vector2)transform.position).normalized;
        float dist = Vector2.Distance(transform.position, mousePos);
        float len = Mathf.Min(dist, maxLineLength);
        int count = Mathf.RoundToInt((len / maxLineLength) * maxPoints);

        foreach (Transform child in transform) Destroy(child.gameObject);

        for (int i = 1; i <= count; i++)
        {
            Vector2 pos = (Vector2)transform.position + dir * (i * (len / count));
            if(passIndicatorPrefab) Instantiate(passIndicatorPrefab, pos, Quaternion.identity, transform);
        }
    }

    public void HidePassIndicator() 
    {
        foreach (Transform child in transform) Destroy(child.gameObject);
    }
    
}
