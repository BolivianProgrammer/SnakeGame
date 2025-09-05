using UnityEngine;

public class SnakeController : MonoBehaviour
{
    public float moveInterval = 0.2f; 
    public float moveSpeed = 10f;    
    private Vector2Int gridDirection = Vector2Int.right; 
    private Vector3 targetPosition;
    private float moveTimer;

    void Start()
    {
        targetPosition = RoundToGrid(transform.position);
        transform.position = targetPosition;
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
        {
            if (gridDirection != Vector2Int.down) gridDirection = Vector2Int.up;
        }
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
        {
            if (gridDirection != Vector2Int.up) gridDirection = Vector2Int.down;
        }
        else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
        {
            if (gridDirection != Vector2Int.right) gridDirection = Vector2Int.left;
        }
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
        {
            if (gridDirection != Vector2Int.left) gridDirection = Vector2Int.right;
        }

        moveTimer += Time.deltaTime;
        if (moveTimer >= moveInterval)
        {
            targetPosition += new Vector3(gridDirection.x, gridDirection.y, 0);
            moveTimer = 0f;
        }

        transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);

        float angle = Mathf.Atan2(gridDirection.y, gridDirection.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.AngleAxis(angle - 180f, Vector3.forward);
    }

    Vector3 RoundToGrid(Vector3 position)
    {
        return new Vector3(Mathf.Round(position.x), Mathf.Round(position.y), 0);
    }
}