using UnityEngine;
using UnityEngine.InputSystem;

public class movement : MonoBehaviour
{
    public float speed = 6f;
    public float gravity = -20f;
    public float jumpHeight = 1.5f;
    public float currentSpeed;
    [Header("Звуки шагов")]
    public AudioSource audioSource;       
    public AudioClip[] footstepSounds;    
    public float stepInterval = 0.5f; 

    private CharacterController controller;
    private Vector3 velocity;
    private bool isGrounded;
    private float stepTimer = 0f; 

    void Start()
    {
        controller = GetComponent<CharacterController>();
        if (PlayerSpawnData.hasSavedData)
        {
            CharacterController cc = GetComponent<CharacterController>();
            if (cc != null) cc.enabled = false; // Отключаем, чтобы не застрять в стенах

            // Применяем позицию
            transform.position = PlayerSpawnData.savedPosition;
            
            // Применяем поворот
            transform.rotation = PlayerSpawnData.savedRotation;

            if (cc != null) cc.enabled = true;
            
            // Сбрасываем флаг, чтобы в следующий раз заспавниться нормально
            PlayerSpawnData.hasSavedData = false; 
        }
    }

    void Update()
    {
        isGrounded = controller.isGrounded;

        if (isGrounded && velocity.y < 0)
        {
            velocity.y = -2f;
        }

        Vector2 moveInput = Vector2.zero;

        if (Keyboard.current.wKey.isPressed) moveInput.y += 1;
        if (Keyboard.current.sKey.isPressed) moveInput.y -= 1;
        if (Keyboard.current.aKey.isPressed) moveInput.x -= 1;
        if (Keyboard.current.dKey.isPressed) moveInput.x += 1;

        moveInput = moveInput.normalized;
        Vector3 move = transform.right * moveInput.x + transform.forward * moveInput.y;

        Vector3 lastPos = transform.position;
        controller.Move(move * speed * Time.deltaTime);
        Vector3 currentPos = transform.position;

        float distanceMoved = Vector3.Distance(new Vector3(lastPos.x, 0, lastPos.z), new Vector3(currentPos.x, 0, currentPos.z));

        currentSpeed = distanceMoved / Time.deltaTime;

        if (isGrounded && move.magnitude > 0.1f)
        {
            stepTimer += Time.deltaTime;
            if (stepTimer >= stepInterval)
            {
                PlayFootstep();
                stepTimer = 0f;
            }
        }
        else
        {
            stepTimer = 0f;
        }

        controller.Move(move * speed * Time.deltaTime);

        if (Keyboard.current.spaceKey.wasPressedThisFrame && isGrounded)
        {
            velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
        }

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void PlayFootstep()
    {
        if (audioSource != null && footstepSounds.Length > 0)
        {
            int randomIndex = Random.Range(0, footstepSounds.Length);
            audioSource.PlayOneShot(footstepSounds[randomIndex]);
        }
    }
}