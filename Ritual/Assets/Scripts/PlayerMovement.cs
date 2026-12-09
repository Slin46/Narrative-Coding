using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 3f;

    public bool canMove = true;

    private Rigidbody2D rb;
    private Animator animator;
    [SerializeField] private AudioSource footsteps;

    private float horizontal;

    [SerializeField] private float idleDirection = 0f;
    public bool FacesLeft => idleDirection == 1f;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        animator = GetComponent<Animator>();

        if (footsteps == null)
        {
            AudioClip clip = Resources.Load<AudioClip>("Footstep");
            if (clip != null)
            {
                footsteps = gameObject.AddComponent<AudioSource>();
                footsteps.clip = clip;
                footsteps.loop = true;
                footsteps.playOnAwake = false;
                footsteps.volume = 0.2f;
                footsteps.pitch = 1.2f;
            }
        }

        animator.SetFloat("IdleDirection", idleDirection);
    }

    void Update()
    {
        if (Time.timeScale == 0f)
        {
            if (footsteps != null && footsteps.isPlaying)
            {
                footsteps.Stop();
            }

            horizontal = 0f;
            animator.SetBool("IsWalking", false);
            return;
        }

        horizontal = 0f;

        if (Input.GetKey(KeyCode.W))
        {
            idleDirection = 2f;

            animator.SetBool("IsWalking", false);
            animator.SetFloat("IdleDirection", idleDirection);
        }

        if (!canMove)
        {
            if (footsteps != null && footsteps.isPlaying)
            {
                footsteps.Stop();
            }

            horizontal = 0f;
            animator.SetBool("IsWalking", false);
            rb.linearVelocity = Vector2.zero;
            return;
        }

        else if (Input.GetKey(KeyCode.A))
        {
            horizontal = -1f;
            idleDirection = 1f;

            animator.SetInteger("WalkDirection", -1);
            animator.SetFloat("IdleDirection", idleDirection);
            animator.SetBool("IsWalking", true);
        }

        else if (Input.GetKey(KeyCode.D))
        {
            horizontal = 1f;
            idleDirection = 0f;

            animator.SetInteger("WalkDirection", 1);
            animator.SetFloat("IdleDirection", idleDirection);
            animator.SetBool("IsWalking", true);
        }

        else if (Input.GetKey(KeyCode.S))
        {
            idleDirection = 3f;
            animator.SetBool("IsWalking", false);
            animator.SetFloat("IdleDirection", idleDirection);
        }

        else
        {
            animator.SetBool("IsWalking", false);
            animator.SetFloat("IdleDirection", idleDirection);
        }

        if (footsteps != null)
        {
            if (horizontal != 0f && !footsteps.isPlaying)
            {
                footsteps.Play();
            }
            else if (horizontal == 0f && footsteps.isPlaying)
            {
                footsteps.Stop();
            }
        }
    }

    void FixedUpdate()
    {
        rb.linearVelocity = new Vector2(horizontal * moveSpeed, 0f);
    }
}
