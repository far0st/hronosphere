using UnityEngine;

public class HitBox : MonoBehaviour
{
    public enum BodyPart { Head, Torso, WeakSpot }

    public BodyPart partType = BodyPart.Torso;
    public float damageMultiplier = 1f;
}