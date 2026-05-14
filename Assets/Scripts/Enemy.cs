using System.Collections.Generic;
using UnityEngine;

public class Enemy : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 0.5f; 
    public Transform leftBoundary; 
    public Transform rightBoundary; 

    [Header("Rewind Settings")]
    public bool isRewinding = false; 
    public float rewindDuration = 3f; // �^��������ɶ�

    private bool movingRight = true; 
    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    private List<EnemyState> stateHistory = new List<EnemyState>(); // �O�����A
    private float rewindTimer = 0f;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Update()
    {
        if (Input.GetKey(KeyCode.R))
        {
            if (!isRewinding)
            {
                StartRewind();
            }
            Rewind();
        }
        else
        {
            if (isRewinding)
            {
                StopRewind();
            }
            RecordState();
            Move();
        }
    }

    private void Move()
    {
        if (movingRight)
        {
            rb.linearVelocity = new Vector2(moveSpeed, rb.linearVelocity.y);
            spriteRenderer.flipX = false;

            if (transform.position.x >= rightBoundary.position.x)
            {
                Flip();
                movingRight = false;
            }
        }
        else
        {
            rb.linearVelocity = new Vector2(-moveSpeed, rb.linearVelocity.y);
            spriteRenderer.flipX = true;

            if (transform.position.x <= leftBoundary.position.x)
            {
                Flip();
                movingRight = true;
            }
        }
    }

    private void Flip()
    {
        Vector3 localScale = transform.localScale;
        transform.localScale = localScale;
    }

    private void RecordState()
    {
        stateHistory.Insert(0, new EnemyState(transform.position, movingRight));
        if (stateHistory.Count > Mathf.CeilToInt(rewindDuration / Time.fixedDeltaTime))
        {
            stateHistory.RemoveAt(stateHistory.Count - 1);
        }
    }

    private void Rewind()
    {
        if (stateHistory.Count > 0 && rewindTimer < rewindDuration)
        {
            EnemyState lastState = stateHistory[0];
            transform.position = lastState.Position;
            movingRight = lastState.MovingRight;

            stateHistory.RemoveAt(0);
            rewindTimer += Time.deltaTime;
        }
        else
        {
            StopRewind();
        }
    }

    private void StartRewind()
    {
        isRewinding = true;
        rewindTimer = 0f;
        rb.linearVelocity = Vector2.zero;
    }

    private void StopRewind()
    {
        isRewinding = false;
        rewindTimer = 0f;
    }

    private void OnDrawGizmos()
    {
        if (leftBoundary != null && rightBoundary != null)
        {
            Gizmos.color = Color.red;
            Gizmos.DrawLine(leftBoundary.position, rightBoundary.position);
        }
    }

    private struct EnemyState
    {
        public Vector3 Position { get; }
        public bool MovingRight { get; }

        public EnemyState(Vector3 position, bool movingRight)
        {
            Position = position;
            MovingRight = movingRight;
        }
    }
}
