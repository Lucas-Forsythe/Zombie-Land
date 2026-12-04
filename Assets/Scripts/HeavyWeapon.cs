using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem;

public class HeavyWeapon : MonoBehaviour
{
    [Header("Weapon Stats")]
    public int attackDamage = 25;
    public float attackRange = 5f;
    public float attackCooldown = 1.5f;
    public float shockwaveForce = 20f;

    [Header("References")]
    public Transform attackPoint;         
    public LayerMask enemyLayer;

    [Header("Visual Effects")]
    public GameObject ShockwaveEffect;

    [Header("Inventory Status")]
    public bool isUnlocked = false;

    private float nextAttackTime = 0f;

    // Update is called once per frame
    void Update()
    {
        if (!isUnlocked) return;

        if (Keyboard.current.rKey.wasPressedThisFrame)
        {
            TriggerAttack();
        }
    }

    private void TriggerAttack()
    {
        if (Time.time < nextAttackTime) return;
        nextAttackTime = Time.time + attackCooldown;

        ExecuteShockwave();
    }

    private void ExecuteShockwave()
    {
        // Spans visual shockwave on the attack point.
        if (ShockwaveEffect != null)
        {
            Instantiate(ShockwaveEffect, attackPoint.position, Quaternion.identity);
        }
        Collider[] hitEnemies = Physics.OverlapSphere(attackPoint.position, attackRange, enemyLayer);

        foreach (Collider enemy in hitEnemies)
        {
            EnemyHP enemyHealth = enemy.GetComponentInParent<EnemyHP>();
            if (enemyHealth != null)
            {
                enemyHealth.TakeDamage(attackDamage);
                Debug.Log("The Sledge Hammer hit the enemy!");
            }

            NavMeshAgent agent = enemy.GetComponentInParent<NavMeshAgent>();
            if (agent != null)
            {
                Vector3 knockbackDirection = (enemy.transform.position - transform.position).normalized;
                knockbackDirection.y = 0;
                agent.velocity = knockbackDirection * shockwaveForce;
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (attackPoint == null) return;
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(attackPoint.position, attackRange);
    }
}
