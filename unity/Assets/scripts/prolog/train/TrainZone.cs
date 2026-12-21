using UnityEngine;

public class TrainZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            movement moveScript = other.GetComponent<movement>();
            if (moveScript != null) 
            {
                moveScript.enabled = false; // Выключаем ходьбу
            }
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            movement moveScript = other.GetComponent<movement>();
            if (moveScript != null) 
            {
                moveScript.enabled = true; // Включаем ходьбу
            }
        }
    }
}