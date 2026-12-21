using UnityEngine;

public class ArtifactDash : MonoBehaviour
{
    [Header("Игрок (на котором висит Dash)")]
    public GameObject player;

    public void PickUp()
    {
        if (player != null)
        {
            Dash dash = player.GetComponent<Dash>();
            if (dash != null)
                dash.enabled = true;
        }

        Destroy(gameObject);
    }
}