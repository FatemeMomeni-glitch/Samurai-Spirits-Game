using UnityEngine;
using System.Collections.Generic;

public class Enemy : MonoBehaviour
{
    public EnemyType type;
    public float speed = 3f;
    public Vector3 targetPosition;
    public Transform arrowTransform;
    public Vector2 weakPointDirection = Vector2.up;
    public GameObject splitPrefab;
    public SpriteRenderer bodyRenderer;
    
    [SerializeField] private bool isDead = false;  // ← SerializeField برای دیدن در Inspector
    
    public enum EnemyType { Directional, Splitter, GoodSpirit }
    
    void Awake()
    {
        Debug.Log("Enemy Awake - isDead: " + isDead);
    }
    
    void Start()
    {
        Debug.Log("Enemy Start - isDead: " + isDead + " speed: " + speed);
        
        if (bodyRenderer == null)
            bodyRenderer = GetComponentInChildren<SpriteRenderer>();
            
        SetupVisuals();
    }
    
    void SetupVisuals()
    {
        switch (type)
        {
            case EnemyType.Directional:
                bodyRenderer.color = Color.red;
                if (arrowTransform != null)
                {
                    float angle = Mathf.Atan2(weakPointDirection.y, weakPointDirection.x) * Mathf.Rad2Deg;
                    arrowTransform.rotation = Quaternion.Euler(0, 0, angle - 90);
                }
                break;
            case EnemyType.Splitter:
                bodyRenderer.color = Color.magenta;
                break;
            case EnemyType.GoodSpirit:
                bodyRenderer.color = Color.green;
                break;
        }
    }
    
    void Update()
    {
        // دیباگ هر فریم
        if (Time.frameCount % 60 == 0)  // هر 60 فریم یک بار
        {
            Debug.Log("Update - Pos: " + transform.position + " isDead: " + isDead + " timescale: " + Time.timeScale);
        }
        
        if (isDead) return;
        
        // حرکت
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, speed * Time.deltaTime);
        transform.Rotate(0, 0, 30 * Time.deltaTime);
        
        // چک رسیدن
        float dist = Vector3.Distance(transform.position, targetPosition);
        if (dist < 0.5f)
        {
            Debug.Log("Reached center!");
            HitPlayer();
            Die();
        }
    }
    
    public void OnSwipe(Vector2 swipeDirection, List<Vector3> swipePoints)
    {
        if (isDead) return;
        
        switch (type)
        {
            case EnemyType.Directional:
                CheckDirectionalSwipe(swipeDirection);
                break;
            case EnemyType.Splitter:
                Split();
                break;
            case EnemyType.GoodSpirit:
                HitPlayer();
                Die();
                break;
        }
    }
    
    public void OnTap()
    {
        if (isDead) return;
        
        if (type == EnemyType.GoodSpirit)
        {
            AddScore(50);
            Die();
        }
        else
        {
            HitPlayer();
        }
    }
    
    void CheckDirectionalSwipe(Vector2 swipeDir)
    {
        float dot = Vector2.Dot(swipeDir.normalized, weakPointDirection.normalized);
        
        if (dot > 0.7f)
        {
            AddScore(100);
            Die();
        }
        else
        {
            StartCoroutine(BlockEffect());
        }
    }
    
    System.Collections.IEnumerator BlockEffect()
    {
        bodyRenderer.color = Color.gray;
        yield return new WaitForSeconds(0.2f);
        bodyRenderer.color = (type == EnemyType.Directional) ? Color.red : Color.magenta;
    }
    
    void Split()
    {
        for (int i = 0; i < 2; i++)
        {
            if (splitPrefab != null)
            {
                Vector2 offset = Random.insideUnitCircle * 0.5f;
                GameObject small = Instantiate(splitPrefab, transform.position + (Vector3)offset, Quaternion.identity);
                
                Enemy smallEnemy = small.GetComponent<Enemy>();
                if (smallEnemy != null)
                {
                    smallEnemy.speed = speed * 1.5f;
                    smallEnemy.targetPosition = targetPosition;
                    smallEnemy.type = EnemyType.Directional;
                    smallEnemy.weakPointDirection = Random.insideUnitCircle.normalized;
                }
            }
        }
        
        Die();
    }
    
    void HitPlayer()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.LoseHealth();
    }
    
    void AddScore(int points)
    {
        if (GameManager.Instance != null)
            GameManager.Instance.AddScore(points);
    }
    
    void Die()
    {
        isDead = true;
        Destroy(gameObject);
    }
}