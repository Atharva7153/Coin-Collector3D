using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public GameInput gameInput;
    public float moveSpeed = 5f;
    public bool canMove = true;

    public AudioSource walkingSound;

    private Rigidbody rb;
    private Vector3 moveDirection;

    void Awake()
    {
        gameInput = GetComponent<GameInput>();
        rb = GetComponentInChildren<Rigidbody>();
        walkingSound = GetComponent<AudioSource>();
    }

    void FixedUpdate()
    {
        Vector2 inputVector = gameInput.getMovementVector();
        moveDirection = new Vector3(inputVector.x, 0, inputVector.y);

        if (gameInput.isInteractPressed())
        {
            Debug.Log("Interact button pressed");
        }
        if (canMove)
        {
            if(gameInput.isSpeedBoostPressed())
            {
                moveSpeed = 5f;
            }
            else
            {
                moveSpeed = 5f;
            }
            rb.MovePosition(rb.position + moveDirection * moveSpeed * Time.fixedDeltaTime);

            if (moveDirection != Vector3.zero)
            {
                transform.forward += moveDirection.normalized;

                if (!walkingSound.isPlaying)
                    walkingSound.Play();
            }
            else
            {
                walkingSound.Stop();
            }
        }
        else
        {
            walkingSound.Stop();
        }
    }

    // void FixedUpdate()
    // {
    //     if (canMove)
    //     {
    //         rb.MovePosition(rb.position + moveDirection * moveSpeed * Time.fixedDeltaTime);
    //     }
    // }

    public void SetCanMove(bool canMove)
    {
        this.canMove = canMove;
    }
}