using UnityEngine;

public class Goal : MonoBehaviour
{
    public string defendingTeam; // "TeamA" або "TeamB"
    public float goalLineX = 8.5f; 

    private void OnTriggerStay2D(Collider2D collision)
    {
        if (collision.CompareTag("Ball"))
        {
            Ball ballScript = collision.GetComponent<Ball>();
            float ballX = collision.transform.position.x;
            bool isGoal = false;

            // 1. Перевірка глибини (м'яч має залетіти глибоко)
            if (defendingTeam == "TeamA" && ballX < -Mathf.Abs(goalLineX)) isGoal = true;
            else if (defendingTeam == "TeamB" && ballX > Mathf.Abs(goalLineX)) isGoal = true;

            if (isGoal)
            {
                // ПЕРЕВІРКА НА АВТОГОЛ
                // Якщо ворота TeamA, а останній торкнувся TeamA -> це автогол. ІГНОРУЄМО.
                if (ballScript != null && ballScript.lastTeamTouched == defendingTeam)
                {
                    // Можна просто відбити м'яч назад у поле, не зараховуючи гол
                    Rigidbody2D rb = collision.GetComponent<Rigidbody2D>();
                    rb.velocity = new Vector2(defendingTeam == "TeamA" ? 10f : -10f, 0); // Викидаємо з воріт
                    return; // ВИХІД, гол не рахуємо
                }

                // Якщо все чесно зараховуємо
                if (defendingTeam == "TeamA") GameManager.Instance.AddScore("TeamB");
                else if (defendingTeam == "TeamB") GameManager.Instance.AddScore("TeamA");
                
                collision.GetComponent<Rigidbody2D>().velocity = Vector2.zero;
                collision.transform.position = Vector3.zero; 
            }
        }
    }
}

















