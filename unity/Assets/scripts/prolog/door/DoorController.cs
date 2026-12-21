using UnityEngine;
using System.Collections;

public class DoorController : MonoBehaviour
{
    [Header("Детали двери (6 штук: 2 двери + 4 стекла)")]
    public Animator[] doorParts;

    [Header("Кнопки, которые открывают эту дверь")]
    public DoorButton[] buttons;

    [Header("Название триггера для открытия")]
    public string openTriggerName = "Open";

    [Header("Объект, который включится после анимации")]
    public GameObject nextLevelTrigger;

    [Header("Аниматоры, чьё окончание анимации ждём")]
    [Tooltip("Перетащи сюда дочерние объекты с Animator, у которых проигрывается open")]
    public Animator[] animatorsToWait;

    private bool isOpening = false;

    void Start()
    {
        foreach (DoorButton button in buttons)
        {
            if (button != null)
                button.doorController = this;
        }

        if (nextLevelTrigger != null)
            nextLevelTrigger.SetActive(false);
    }

    public void OpenDoor()
    {
        if (isOpening) return;
        isOpening = true;

        foreach (Animator anim in doorParts)
        {
            if (anim != null)
                anim.SetTrigger(openTriggerName);
        }

        StartCoroutine(WaitForAllAnimationsEnd());
    }

    IEnumerator WaitForAllAnimationsEnd()
    {
        Animator[] anims = (animatorsToWait != null && animatorsToWait.Length > 0)
            ? animatorsToWait
            : doorParts;

        bool anyStillPlaying = true;

        while (anyStillPlaying)
        {
            anyStillPlaying = false;

            foreach (Animator anim in anims)
            {
                if (anim == null) continue;

                AnimatorStateInfo stateInfo = anim.GetCurrentAnimatorStateInfo(0);

                if (stateInfo.IsName("open") && stateInfo.normalizedTime < 1f)
                {
                    anyStillPlaying = true;
                    break;
                }
            }

            yield return null;
        }

        if (nextLevelTrigger != null)
            nextLevelTrigger.SetActive(true);

        isOpening = false;
    }
}