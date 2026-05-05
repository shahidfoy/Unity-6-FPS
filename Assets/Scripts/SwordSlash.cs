using UnityEngine;
using System.Collections;

public class SwordSlash : MonoBehaviour
{
    public float damageAmount = 20f;
    public GameObject impactEffect, damageEffect;
    public float lifetime = 0.3f;
    public float fadeSpeed = 5f;
    public float shakeIntensity = 0.1f;
    public float shakeDuration = 0.1f;
    public float hitPauseDuration = 0.05f;
    
    public Vector3 startScale = new Vector3(2f, 1f, 1f);
    public Vector3 endScale = new Vector3(4f, 2f, 1f);
    
    private SpriteRenderer sr;
    private float timer;

    void Start()
    {
        sr = GetComponentInChildren<SpriteRenderer>();
        if (sr != null) sr.transform.localScale = startScale;
        
        Destroy(gameObject, lifetime);
        timer = lifetime;

        // Shake camera slightly on swing
        if (CameraShake.instance != null)
        {
            CameraShake.instance.Shake(0.05f, 0.1f);
        }
    }

    void Update()
    {
        timer -= Time.deltaTime;
        float progress = 1f - (timer / lifetime);
        
        if (sr != null)
        {
            // Fade out
            Color c = sr.color;
            c.a = Mathf.Lerp(1, 0, progress);
            sr.color = c;
            
            // Scale up to make it bolder
            sr.transform.localScale = Vector3.Lerp(startScale, endScale, progress);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Enemy"))
        {
            if (damageEffect != null)
            {
                Instantiate(damageEffect, transform.position, Quaternion.identity);
            }
            
            EnemyController enemy = other.GetComponent<EnemyController>();
            if (enemy != null)
            {
                enemy.TakeDamage(damageAmount);
            }

            if (CameraShake.instance != null)
            {
                CameraShake.instance.Shake(shakeIntensity, shakeDuration);
            }

            StartCoroutine(HitPause());
        }
        else if (!other.CompareTag("Player") && !other.isTrigger)
        {
            if (impactEffect != null)
            {
                Instantiate(impactEffect, transform.position, Quaternion.identity);
            }
            
            if (CameraShake.instance != null)
            {
                CameraShake.instance.Shake(shakeIntensity * 0.5f, shakeDuration);
            }
        }
    }

    private IEnumerator HitPause()
    {
        Time.timeScale = 0.1f;
        yield return new WaitForSecondsRealtime(hitPauseDuration);
        Time.timeScale = 1f;
    }
}
