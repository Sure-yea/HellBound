using System.Collections;
using UnityEngine;

public class BreakAfterTouch : MonoBehaviour
{
    [SerializeField] private float breakDelay = 2f;
    
    private bool isTouched = false;
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player") && !isTouched)
        {
            isTouched = true;
            StartCoroutine(BreakAfterDelay());
        }
    }
    
    private IEnumerator BreakAfterDelay()
    {
        yield return new WaitForSeconds(breakDelay);
        Destroy(gameObject);
    }
}