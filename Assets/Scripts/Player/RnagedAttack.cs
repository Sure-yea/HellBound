
using UnityEngine;

public class RangedAttack : MonoBehaviour
{
    [SerializeField] private float attackCooldown;
    [SerializeField] private Transform firePoint;
    //[SerializeField] private GameObject[] fireballs;

    private Animator Anim;
    private PlayerMovement PlayerMovement;
    private float cooldownTimer = Mathf.Infinity;
    

    private void Awake()
    {
        Anim = GetComponent<Animator>();
        PlayerMovement = GetComponent<PlayerMovement>();
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.K) && cooldownTimer > attackCooldown && PlayerMovement.canAttack())
            Attack();

        cooldownTimer += Time.deltaTime;
        
    }

    private void Attack()
    {
        Anim.SetTrigger("Attack");
        cooldownTimer = 0;

        
    }
    
    
}
