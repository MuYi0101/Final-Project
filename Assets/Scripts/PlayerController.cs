using UnityEngine;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour
{
    // ���@�ܶq
    public float moveSpeed = 5f;      
    public float jumpForce = 5f;     
    public int maxRewindFrames = 200; // �^�����̤j�V��
    public Animator animator;        
    public Rigidbody2D rb;          

    // �p���ܶq
    private Vector2 movement;        
    private bool isGrounded;          
    private bool isRewinding;        
    private Stack<ObjectState> rewindStates; // �x�s���A

    void Start()
    {
        rewindStates = new Stack<ObjectState>();
    }

    void Update()
    {
        if (!isRewinding)
        {
            movement.x = Input.GetAxisRaw("Horizontal");

            // ���D
            if (Input.GetButtonDown("Jump") && isGrounded)
            {
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce);
            }

            animator.SetFloat("Speed", Mathf.Abs(movement.x));
            animator.SetBool("IsGrounded", isGrounded);
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            StartRewind();
        }
        else if (Input.GetKeyUp(KeyCode.R))
        {
            StopRewind();
        }
    }

    void FixedUpdate()
    {
        if (!isRewinding)
        {
            rb.linearVelocity = new Vector2(movement.x * moveSpeed, rb.linearVelocity.y);
            RecordState();
        }
        else
        {
            RewindState();
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }

    private void RecordState()
    {
        if (rewindStates.Count > maxRewindFrames)
        {
            rewindStates.Pop();
        }

        rewindStates.Push(new ObjectState
        {
            Position = rb.position,
            Velocity = rb.linearVelocity
        });
    }

    private void RewindState()
    {
        if (rewindStates.Count > 0)
        {
            ObjectState lastState = rewindStates.Pop();
            rb.position = lastState.Position;
            rb.linearVelocity = lastState.Velocity;
        }
        else
        {
            StopRewind();
        }
    }

    private void StartRewind()
    {
        isRewinding = true;
        rb.isKinematic = true;
        animator.SetBool("IsRewinding", true);
    }

    private void StopRewind()
    {
        isRewinding = false;
        rb.isKinematic = false;
        animator.SetBool("IsRewinding", false);
    }

    private class ObjectState
    {
        public Vector2 Position { get; set; }
        public Vector2 Velocity { get; set; }
    }
}