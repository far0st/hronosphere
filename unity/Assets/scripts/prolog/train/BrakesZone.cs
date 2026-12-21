using UnityEngine;

public class BrakesZone : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        TrainMovement trainScript = other.GetComponent<TrainMovement>();

        if (trainScript != null)
        {
            trainScript.StartBraking();
        }
    }
}
