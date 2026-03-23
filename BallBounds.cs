using UnityEngine;

public class BallBounds : MonoBehaviour
{
    [Header("Границі поля")]
    public float minX = -8f; // Левый край
    public float maxX = 8f;  // Правый край
    public float minY = -4.5f; // Низ
    public float maxY = 4.5f;  // Верх

    private Rigidbody2D rb;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
    }

    void LateUpdate()
    {
        
        Vector2 currentPos = transform.position;
        Vector2 clampedPos = currentPos;

        bool hitBoundary = false;

        
        if (currentPos.x < minX) 
        {
            clampedPos.x = minX;
            hitBoundary = true;
        }
        else if (currentPos.x > maxX) 
        {
            clampedPos.x = maxX;
            hitBoundary = true;
        }

       
        if (currentPos.y < minY) 
        {
            clampedPos.y = minY;
            hitBoundary = true;
        }
        else if (currentPos.y > maxY) 
        {
            clampedPos.y = maxY;
            hitBoundary = true;
        }

       
        if (hitBoundary)
        {
            transform.position = clampedPos;
            
            
            rb.velocity = rb.velocity * 0.5f; 
        }
    }
    
    
    void OnDrawGizmos()
    {
        Gizmos.color = Color.red;
        Vector3 center = new Vector3((minX + maxX) / 2, (minY + maxY) / 2, 0);
        Vector3 size = new Vector3(maxX - minX, maxY - minY, 1);
        Gizmos.DrawWireCube(center, size);
    }
}