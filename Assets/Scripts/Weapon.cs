using UnityEngine;

public class Weapon : MonoBehaviour
{
    public float range;

    public GameObject muzzleFlare;

    public float flareDisplayTime = 0.1f;

    public bool canAutoFire;
    public float timeBetweenShots = 0.1f;

    public int currentAmmo = 100;
    public int clipSize = 15;
    public int remainingAmmo = 300;

    public int pickupAmount;

    public float damagedAmount = 15f;

    public int sfxIndex;
    
    [Header("Recoil Settings")]
    public Vector3 recoilOffset = new Vector3(0f, 0.1f, -0.2f);
    public float recoilReturnSpeed = 10f;
    public float recoilSnappiness = 20f;
    }
