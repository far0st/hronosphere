using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelTransition : MonoBehaviour
{
    public string sceneToLoad;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            // 1. Сохраняем ТЕКУЩУЮ позицию игрока
            PlayerSpawnData.savedPosition = other.transform.position;
            
            // 2. Сохраняем ТЕКУЩИЙ поворот игрока (камера крутится вместе с ним)
            PlayerSpawnData.savedRotation = other.transform.rotation;
            
            PlayerSpawnData.hasSavedData = true;
            
            // Загружаем сцену
            SceneManager.LoadScene(sceneToLoad);
        }
    }
}