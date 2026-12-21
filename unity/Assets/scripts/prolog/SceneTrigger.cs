using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneTrigger : MonoBehaviour
{
    // Публичная переменная для перетаскивания сцены в инспекторе
    public UnityEngine.Object targetScene; 

    private void OnTriggerEnter(Collider other)
    {
        // Проверяем, что в триггер зашел именно Игрок (по тегу)
        if (other.CompareTag("Player"))
        {
            if (targetScene != null)
            {
                // Загружаем сцену по её имени
                SceneManager.LoadScene(targetScene.name);
            }
            else
            {
                Debug.LogError("Ошибка: Не указана сцена для перехода в триггере " + gameObject.name);
            }
        }
    }
}