using UnityEngine;

public class WeaponRecoil : MonoBehaviour
{
    private Vector3 originalPosition;
    private Vector3 currentOffset;
    private Vector3 targetOffset;

    [HideInInspector] public float returnSpeed = 10f;
    [HideInInspector] public float snappiness = 20f;

    private Weapon weaponSettings;

    void Start()
    {
        originalPosition = transform.localPosition;
        weaponSettings = GetComponent<Weapon>();
        
        if (weaponSettings != null)
        {
            returnSpeed = weaponSettings.recoilReturnSpeed;
            snappiness = weaponSettings.recoilSnappiness;
        }
    }

    void Update()
    {
        // Smoothly return targetOffset to zero
        targetOffset = Vector3.Lerp(targetOffset, Vector3.zero, returnSpeed * Time.deltaTime);
        
        // Smoothly move currentOffset towards targetOffset (snappiness)
        currentOffset = Vector3.Lerp(currentOffset, targetOffset, snappiness * Time.deltaTime);
        
        transform.localPosition = originalPosition + currentOffset;
    }

    public void TriggerRecoil()
    {
        if (weaponSettings == null) return;
        
        // Add recoil kick
        targetOffset += weaponSettings.recoilOffset;
    }

    // Called when weapon is disabled/swapped to ensure it resets
    void OnDisable()
    {
        transform.localPosition = originalPosition;
        currentOffset = Vector3.zero;
        targetOffset = Vector3.zero;
    }
    
    // In case originalPosition needs to be updated (e.g. if the weapon's base position changes)
    public void SetOriginalPosition(Vector3 pos)
    {
        originalPosition = pos;
    }
}
