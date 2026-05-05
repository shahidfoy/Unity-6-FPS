using UnityEngine;

public class SwordSlash : MonoBehaviour
{
    public float damageAmount = 20f;

    public GameObject impactEffect, damageEffect;

    public float lifetime = 0.3f;

    void Start()
    {
        Destroy(gameObject, lifetime);
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            Instantiate(damageEffect, transform.position, Quaternion.identity);
            other.GetComponent<EnemyController>().TakeDamage(damageAmount);
        }
        else
        {
            Instantiate(impactEffect, transform.position, Quaternion.identity);
        }
    }
}
