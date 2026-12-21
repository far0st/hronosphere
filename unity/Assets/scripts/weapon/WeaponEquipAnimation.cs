using UnityEngine;

[RequireComponent(typeof(Animator))]
public class WeaponEquipAnimation : MonoBehaviour
{
    [Header("Имена состояний в Animator")]
    public string equipStateName = "takes";
    public string drawStateName = "draw";

    private Animator animator;

    void Awake()
    {
        animator = GetComponent<Animator>();
    }

    public void PlayEquipAnimation()
    {
        if (animator != null)
        {
            animator.Play(equipStateName, 0, 0f);
        }
    }

    public void PlayDrawAnimation()
    {
        if (animator != null)
        {
            animator.Play(drawStateName, 0, 0f);
        }
    }
}