using UnityEngine;
using System.Collections.Generic;

public class SwipeDetector : MonoBehaviour
{
    public float minSwipeDistance = 30f;
    public LayerMask enemyLayer;
    
    private Vector2 fingerDown;
    private Vector2 fingerUp;
    private bool isSwiping = false;
    private List<Vector3> worldPoints = new List<Vector3>();
    
    private LineRenderer lineRenderer;
    private Camera mainCam;
    
    void Start()
    {
        mainCam = Camera.main;
        
        lineRenderer = gameObject.GetComponent<LineRenderer>();
        if (lineRenderer == null)
            lineRenderer = gameObject.AddComponent<LineRenderer>();
            
        lineRenderer.startWidth = 0.1f;
        lineRenderer.endWidth = 0.05f;
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = Color.cyan;
        lineRenderer.endColor = new Color(0, 1, 1, 0);
        lineRenderer.positionCount = 0;
    }
    
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            StartSwipe(Input.mousePosition);
        }
        else if (Input.GetMouseButton(0) && isSwiping)
        {
            ContinueSwipe(Input.mousePosition);
        }
        else if (Input.GetMouseButtonUp(0) && isSwiping)
        {
            EndSwipe(Input.mousePosition);
        }
    }
    
    void StartSwipe(Vector2 screenPos)
    {
        fingerDown = screenPos;
        isSwiping = true;
        worldPoints.Clear();
        
        Vector3 worldPos = mainCam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 10));
        worldPos.z = 0;
        worldPoints.Add(worldPos);
        
        UpdateLine();
    }
    
    void ContinueSwipe(Vector2 screenPos)
    {
        Vector3 worldPos = mainCam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 10));
        worldPos.z = 0;
        
        if (Vector3.Distance(worldPos, worldPoints[worldPoints.Count - 1]) > 0.05f)
        {
            worldPoints.Add(worldPos);
            UpdateLine();
        }
    }
    
    void EndSwipe(Vector2 screenPos)
    {
        isSwiping = false;
        fingerUp = screenPos;
        
        lineRenderer.positionCount = 0;
        
        float distance = Vector2.Distance(fingerDown, fingerUp);
        
        if (distance < minSwipeDistance)
        {
            HandleTap(fingerDown);
        }
        else
        {
            HandleSwipe();
        }
    }
    
    void UpdateLine()
    {
        lineRenderer.positionCount = worldPoints.Count;
        for (int i = 0; i < worldPoints.Count; i++)
        {
            lineRenderer.SetPosition(i, worldPoints[i]);
        }
    }
    
    void HandleTap(Vector2 screenPos)
    {
        Vector3 worldPos = mainCam.ScreenToWorldPoint(new Vector3(screenPos.x, screenPos.y, 10));
        worldPos.z = 0;
        
        Collider2D[] hits = Physics2D.OverlapCircleAll(worldPos, 0.8f, enemyLayer);
        
        foreach (var hit in hits)
        {
            Enemy enemy = hit.GetComponent<Enemy>();
            if (enemy != null)
            {
                enemy.OnTap();
            }
        }
    }
    
    void HandleSwipe()
    {
        if (worldPoints.Count < 2) return;
        
        Vector2 direction = ((Vector2)worldPoints[worldPoints.Count - 1] - (Vector2)worldPoints[0]).normalized;
        
        for (int i = 0; i < worldPoints.Count; i += 2)
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(worldPoints[i], 0.6f, enemyLayer);
            
            foreach (var hit in hits)
            {
                Enemy enemy = hit.GetComponent<Enemy>();
                if (enemy != null)
                {
                    enemy.OnSwipe(direction, worldPoints);
                    return;
                }
            }
        }
    }
}