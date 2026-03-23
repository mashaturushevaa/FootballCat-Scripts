using UnityEngine;

public class PassIndicator : MonoBehaviour
{
    // Префаб для відображення точок (пунктирної лінії)
    public GameObject pointPrefab;
    public int numberOfPoints = 10; // Кількість точок
    public float lineLength = 5f; // Довжина лінії
    public Transform passTarget; // Мета для пасу

    private void Update()
    {
        if (passTarget != null)
        {
            Vector3 direction = (passTarget.position - transform.position).normalized; // Напрямок до цілі
            Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            mousePosition.z = 0; // Прибираємо Z-координату, тому що працюємо у 2D

            // Видаляємо старі точки
            foreach (Transform child in transform)
            {
                Destroy(child.gameObject);
            }

            // Створюємо нові точки вздовж лінії
            for (int i = 1; i <= numberOfPoints; i++)
            {
                Vector3 pointPosition = transform.position + direction * (i * (lineLength / numberOfPoints));
                GameObject point = Instantiate(pointPrefab, pointPosition, Quaternion.identity);
                point.transform.parent = transform; // Робимо крапку дочірнім об'єктом, щоб не розмножувалися об'єкти
            }
        }
    }
}



