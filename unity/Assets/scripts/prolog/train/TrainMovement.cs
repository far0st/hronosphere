using UnityEngine;

public class TrainMovement : MonoBehaviour
{
    [Header("Настройки поезда")]
    public float currentSpeed = 30f;
    public Transform stopPoint;
    public Transform trainFront; 

    [Header("Ограничения обзора в поезде")]
    public float minLookAngle = -50f; // Поставь нормальные значения
    public float maxLookAngle = 170f;

    [Header("Ссылки на игрока")]
    public GameObject player;
    public Transform playerStartPoint; 

    [Header("Звуки поезда")]
    public AudioSource engineAudio; 
    public AudioSource brakeAudioSource; 
    public AudioClip brakeSoundClip; 
    public float brakeSoundThreshold = 15f; 

    private float calculatedDeceleration = 1f;
    private bool isBraking = false;
    private bool hasStopped = false;
    private bool hasPlayedBrakeSound = false; 
    private bool isPlayerReleased = false; 
    
    private Vector3 lastTrainPos;

    void Start()
    {
        lastTrainPos = transform.position;

        if (player == null)
        {
            player = GameObject.FindGameObjectWithTag("Player");
        }

        if (player != null)
        {
            if (playerStartPoint != null)
            {
                player.transform.position = playerStartPoint.position;
                player.transform.rotation = playerStartPoint.rotation;
            }

            player.GetComponent<movement>().enabled = false;
            
            camera camScript = player.GetComponentInChildren<camera>();
            if (camScript != null) 
            {
                camScript.swayAmount = 0f; 
                camScript.canLook = true; 
                
                // ВКЛЮЧАЕМ ОГРАНИЧЕНИЕ
                camScript.isLimitEnabled = true;
                camScript.minYLimit = minLookAngle;
                camScript.maxYLimit = maxLookAngle;
            }
        }
    }

    void Update()
    {
        // ... (остальной код Update и торможения без изменений) ...
        if (hasStopped && isPlayerReleased) return;

        if (isBraking)
        {
            currentSpeed -= calculatedDeceleration * Time.deltaTime;

            if (currentSpeed <= brakeSoundThreshold && !hasPlayedBrakeSound && brakeSoundClip != null)
            {
                brakeAudioSource.PlayOneShot(brakeSoundClip);
                hasPlayedBrakeSound = true; 
            }

            float distanceToStop = Vector3.Distance(
                new Vector3(0, 0, trainFront.position.z),
                new Vector3(0, 0, stopPoint.position.z)
            );

            if (currentSpeed <= 0 || distanceToStop <= 0.2f)
            {
                currentSpeed = 0;
                hasStopped = true;
                
                if (engineAudio != null) engineAudio.Stop();
            }
        }

        if (hasStopped && !isPlayerReleased)
        {
            if (!brakeAudioSource.isPlaying || brakeSoundClip == null)
            {
                ReleasePlayer();
                isPlayerReleased = true;
            }
        }
        
        transform.Translate(-Vector3.forward * currentSpeed * Time.deltaTime);

        if (player != null && !isPlayerReleased)
        {
            Vector3 trainDelta = transform.position - lastTrainPos;
            player.transform.position += trainDelta; 
        }

        lastTrainPos = transform.position;
    }

    void ReleasePlayer()
    {
        if (player != null)
        {
            player.GetComponent<movement>().enabled = true; 
            
            camera camScript = player.GetComponentInChildren<camera>();
            if (camScript != null) 
            {
                camScript.swayAmount = 2f;
                
                // ВЫКЛЮЧАЕМ ОГРАНИЧЕНИЕ
                camScript.isLimitEnabled = false; 
            }
        }
    }
    // ... (StartBraking без изменений) ...
    public void StartBraking()
    {
        if (!hasStopped && stopPoint != null && trainFront != null)
        {
            isBraking = true;
            float distanceToStop = Vector3.Distance(
                new Vector3(0, 0, trainFront.position.z),
                new Vector3(0, 0, stopPoint.position.z)
            );

            if(distanceToStop > 0.1f)
            {
                calculatedDeceleration = (currentSpeed * currentSpeed) / (2f * distanceToStop);
            }
        }
    }
}