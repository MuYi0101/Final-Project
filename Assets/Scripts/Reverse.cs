using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Reverse : MonoBehaviour
{
    public Stack<Data> datas = new Stack<Data>(); // 使用 Stack<Data>
    public SpriteRenderer spriteRenderer;
    public Animator animator;
    private bool isRewinding = false;
    public float playSec = 3f; // 動畫播放總時長
    private float normalizedTime = 1f; 
    public class Data
    {
        public Vector2 position;
        public bool facingRight;
        public float normalizedTime;
    }

    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (spriteRenderer == null)
        {
            Debug.LogError("SpriteRenderer component not found!");
        }

        animator = GetComponent<Animator>();
        if (animator == null)
        {
            Debug.LogError("Animator component not found!");
        }
    }

    void SaveData()
    {
        if (animator != null)
        {
            Data data = new Data
            {
                position = transform.position,
                facingRight = !spriteRenderer.flipX,
                normalizedTime = animator.GetCurrentAnimatorStateInfo(0).normalizedTime % 1f // 获取当前动画进度
            };

            datas.Push(data);
        }
        else
        {
            Debug.LogWarning("Animator is null, skipping SaveData.");
        }
    }

    Data LoadData()
    {
        if (datas.Count > 1)
        {
            return datas.Pop();
        }
        else if (datas.Count > 0)
        {
            return datas.Peek();
        }
        return null;
    }

    void ShowData(Data data)
    {
        if (data == null)
        {
            Debug.LogWarning("Data is null in ShowData.");
            return;
        }

        // 設置位置和方向
        transform.position = data.position;
        spriteRenderer.flipX = !data.facingRight;

        // 恢復動畫進度
        if (animator != null)
        {
            animator.enabled = true;
            animator.Play("ani", -1, data.normalizedTime);
            animator.Update(0); // 立即刷新動畫狀態
            Debug.Log($"Restoring animation to time: {data.normalizedTime}");
        }
    }

    private void FixedUpdate()
    {
        if (Input.GetKey(KeyCode.R)) // 回溯中
        {
            isRewinding = true;

            Data data = LoadData();
            if (data != null)
            {
                ShowData(data);
                GetComponent<Rigidbody2D>().gravityScale = 0; // 暂停重力
            }
        }
        else // 回溯结束
        {
            if (isRewinding)
            {
                // 停止回溯，重置動畫播放狀態
                isRewinding = false;
                Debug.Log("Rewind stopped, resuming normal playback.");
            }

            SaveData();
            GetComponent<Rigidbody2D>().gravityScale = 1; // 恢復重力

            // 動畫播放回復
            if (normalizedTime < 1f)
            {
                normalizedTime += Time.deltaTime / playSec;
                normalizedTime = Mathf.Clamp01(normalizedTime);
            }
        }
    }
}