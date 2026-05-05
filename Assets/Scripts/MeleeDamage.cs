using System.Collections.Generic;
using UnityEngine;

public class MeleeDamage : MonoBehaviour
{
    public float damageAmount = 15f;
    public float ricochetForceMultiplier = 1.5f;
    public GameObject damageEffect;

    private HashSet<EnemyController> hitEnemies = new HashSet<EnemyController>();

    private void OnEnable()
    {
        hitEnemies.Clear();
    }

    private void OnTriggerEnter(Collider other)
    {
        // 🔴 Enemy Damage
        if (other.CompareTag("Enemy"))
        {
            EnemyController enemy = other.GetComponent<EnemyController>();

            if (enemy != null && !hitEnemies.Contains(enemy))
            {
                Instantiate(damageEffect, other.ClosestPoint(transform.position), Quaternion.identity);
                enemy.TakeDamage(damageAmount);
                hitEnemies.Add(enemy);
            }
        }

        // 🔵 Projectile Ricochet
        if (other.CompareTag("Projectile"))
        {
            Rigidbody rb = other.GetComponent<Rigidbody>();

            if (rb != null)
            {
                // Reflect direction based on hit direction
                //Vector3 reflectDir = Vector3.Reflect(rb.linearVelocity.normalized, transform.forward);

                //rb.linearVelocity = reflectDir * rb.linearVelocity.magnitude * ricochetForceMultiplier;

                Vector3 newDir = Camera.main.transform.forward;
                rb.linearVelocity = newDir * rb.linearVelocity.magnitude * ricochetForceMultiplier;

                // Optional: rotate projectile to match direction
                rb.transform.forward = newDir;

                Debug.Log("Projectile ricocheted!");
            }

            //// Optional: switch ownership so it damages enemies instead of player
            //Projectile proj = other.GetComponent<Projectile>();
            //if (proj != null)
            //{
            //    proj.SetOwnerToPlayer(); // you'll implement this
            //}
        }
    }
}
