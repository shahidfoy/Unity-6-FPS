using UnityEngine;

public class EffectAutoDestroy : MonoBehaviour
{
    public float lifetime = 0.5f;
    public float fadeSpeed = 2f;
    private SpriteRenderer sr;
    private float timer;

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        timer = lifetime;
        Destroy(gameObject, lifetime);
    }

    void Update()
    {
        timer -= Time.deltaTime;
        if (sr != null)
        {
            Color c = sr.color;
            c.a = Mathf.Lerp(0, 1, timer / lifetime);
            sr.color = c;
        }
        transform.localScale += Vector3.one * Time.deltaTime;
    }
}
