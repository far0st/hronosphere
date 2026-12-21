using UnityEngine;

public class raycast_marker : MonoBehaviour
{
    [Header("Маркер взаимодействия")]
    public string objectName = "Предмет";

    [Header("Текст подсказки для UI")]
    [Tooltip("Например: 'Нажмите E, чтобы открыть дверь'")]
    public string interactText = "Нажмите E для взаимодействия";
}