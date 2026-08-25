using System.Collections;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField] private float moveDistanceX = 5f; // Horizontal movement
    [SerializeField] private float moveDistanceY = 0f; // Vertical movement
    [SerializeField] private float speed = 2f;
    [SerializeField] private float waitTime = 1f;
    
    private Vector3 startPos;
    private Vector3 pointA;
    private Vector3 pointB;
    private bool movingToB = true;
    private bool isWaiting = false;
    
    void Start()
    {
        startPos = transform.position;
        
        // Calculate positions with X and Y offsets
        pointA = startPos - new Vector3(moveDistanceX / 2f, moveDistanceY / 2f, 0);
        pointB = startPos + new Vector3(moveDistanceX / 2f, moveDistanceY / 2f, 0);
        
        transform.position = pointA;
    }
    
    void Update()
    {
        if (isWaiting) return;
        
        if (movingToB)
        {
            transform.position = Vector3.MoveTowards(transform.position, pointB, speed * Time.deltaTime);
            
            if (Vector3.Distance(transform.position, pointB) < 0.01f)
            {
                StartCoroutine(WaitAndChangeDirection());
            }
        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position, pointA, speed * Time.deltaTime);
            
            if (Vector3.Distance(transform.position, pointA) < 0.01f)
            {
                StartCoroutine(WaitAndChangeDirection());
            }
        }
    }
    
    IEnumerator WaitAndChangeDirection()
    {
        isWaiting = true;
        yield return new WaitForSeconds(waitTime);
        movingToB = !movingToB;
        isWaiting = false;
    }
    
    // STICK PLAYER TO PLATFORM!
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(transform);
        }
    }
    
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            collision.transform.SetParent(null);
        }
    }
}