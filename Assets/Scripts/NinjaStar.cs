using UnityEngine;

public class NinjaStar : MonoBehaviour
{
    public float moveSpeed = 40f, damageAmount = 5f;

    public Rigidbody theRB;

    public GameObject impactEffect, damageEffect;

    public float lifetime = 5f;

    private Vector3 direction;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    public void SetDirection(Vector3 dir)
    {
        direction = dir.normalized;

        theRB.linearVelocity = direction * moveSpeed;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            Instantiate(damageEffect, transform.position, Quaternion.identity);
            other.GetComponent<EnemyController>().TakeDamage(damageAmount);
            Destroy(gameObject);
        }
        else
        {
            Instantiate(impactEffect, transform.position, Quaternion.identity);
            Destroy(gameObject);
        }
    }
}
