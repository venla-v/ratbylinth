using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    public float speed = 5f;
    private Rigidbody2D rb;
    public bool ratIsAlive = true;
    [SerializeField] private Animator animator;

    public AudioSource audioWalkingRat;


   
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeRotation;

        if (animator == null)
        {
            animator = GetComponent<Animator>();
        }
    }

    public void IsDying()
    {
        animator.SetTrigger("IsDying");
    }

    
    public void ResetAnimation()
    {
        if (animator != null)
        {
            animator.Rebind();
            animator.Update(0f);
        }
    }
    
    // Moving the rat based on keyboard input
    void Update()
    {
        Vector2 move = Vector2.zero;

        if (!ratIsAlive)
        {
            rb.linearVelocity = Vector2.zero;

            if (audioWalkingRat != null && audioWalkingRat.isPlaying)
            {
                audioWalkingRat.Pause();
            }

            return;
        }

        if (ratIsAlive && Keyboard.current.wKey.isPressed) 
        {
            move += Vector2.up;
            transform.rotation = Quaternion.Euler(0, 0, 0);
        }
        if (ratIsAlive && Keyboard.current.sKey.isPressed)
        {
            move += Vector2.down;
            transform.rotation = Quaternion.Euler(0, 0, -180);
        }
        if (ratIsAlive && Keyboard.current.aKey.isPressed)
        {
            move += Vector2.left;
            transform.rotation = Quaternion.Euler(0, 0, -270);
        }
        if (ratIsAlive && Keyboard.current.dKey.isPressed)
        {
            move += Vector2.right;
            transform.rotation = Quaternion.Euler(0, 0, -90);
        }

        bool isMoving = move.sqrMagnitude > 0;

        if (isMoving && !audioWalkingRat.isPlaying)
        {
            audioWalkingRat.time = 1f;
            audioWalkingRat.Play();
        }
        else if (!isMoving && audioWalkingRat.isPlaying)
        {
            audioWalkingRat.Pause();
        }

        rb.linearVelocity = move.normalized * speed;

        if (animator != null)
        {
            animator.SetBool("isRunning", move.magnitude > 0);
        }
    }

}