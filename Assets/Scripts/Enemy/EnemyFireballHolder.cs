/*using UnityEngine;

public class EnemyFireballHolder : MonoBehaviour
{
    [SerializeField] private Transform enemy;

    private void Update()
    {
        transform.localScale = -enemy.localScale;
    }
}
*/

using UnityEngine;

public class EnemyFireballHolder : MonoBehaviour
{
    [SerializeField] private Transform enemy;

    private void Update()
    {
        // Check if enemy still exists! 🔥
        if (enemy != null)
        {
            transform.localScale = -enemy.localScale;
        }
    }
}