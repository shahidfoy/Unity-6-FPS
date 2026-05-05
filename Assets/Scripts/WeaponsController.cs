using UnityEngine;
using System.Collections;
using System;

public class WeaponsController : MonoBehaviour
{
    public float range;

    public Transform cam;

    public LayerMask validLayers;

    public GameObject impactEffect, damageEffect;

    public GameObject muzzleFlare;

    public float flareDisplayTime = 0.1f;
    private float flareCounter;

    public bool canAutoFire;
    public float timeBetweenShots = 0.1f;
    private float shotCounter;

    public int currentAmmo = 100;
    public int clipSize = 15;
    public int remainingAmmo = 300;

    private UIController UIcon;

    public int pickupAmount;

    public float damagedAmount = 15f;

    public Weapon[] weapons;

    private int currentWeapon = 0;

    private int previousWeapon;

    private int sfxIndex;

    public GameObject meleeWeapon;
    public float meleeAttackDuration = 0.5f;
    private float meleeAttackCounter;

    public NinjaStar ninjaStar;
    public bool isSecondaryShooting = false;

    public SwordSlash swordSlash;
    public float[][] swordSlashPatterns;
    private int swordSlashIndex = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        UIcon = FindFirstObjectByType<UIController>();

        SetWeapon(currentWeapon);

        Reload();

        swordSlashPatterns = new float[][]
        {
            new float[] { 0f, -10f, -45f },
            new float[] { 0f, 10f, 45f },
            new float[] { 0f, -8f, -80f }
        };
    }

    // Update is called once per frame
    void Update()
    {
        if (flareCounter > 0)
        {
            flareCounter -= Time.deltaTime;
        }
        else
        {
            muzzleFlare.SetActive(false);
        }

        if (meleeAttackCounter > 0)
        {
            meleeAttackCounter -= Time.deltaTime;
        }
        else
        {
            meleeWeapon.SetActive(false);
        }
    }

    public void Shoot()
    {
        if (isSecondaryShooting)
        {
            return;
        }

        weapons[currentWeapon].gameObject.SetActive(true);

        if (currentAmmo > 0)
        {
            // Debug.Log("Pew Pew!");

            RaycastHit hit;
            if (Physics.Raycast(cam.position, cam.forward, out hit, range, validLayers))
            {
                Debug.Log("Hit: " + hit.transform.name);

                if (hit.transform.tag == "Enemy")
                {
                    Instantiate(damageEffect, hit.point, Quaternion.identity);

                    hit.transform.GetComponent<EnemyController>().TakeDamage(damagedAmount);

                    AudioManager.instance.PlaySFX(0);
                }
                else
                {
                    Instantiate(impactEffect, hit.point, Quaternion.identity);

                    AudioManager.instance.PlaySFX(1);
                }
            }

            muzzleFlare.SetActive(true);
            flareCounter = flareDisplayTime;

            shotCounter = timeBetweenShots;

            currentAmmo--;

            UIcon.UpdateAmmoText(currentAmmo, remainingAmmo);

            AudioManager.instance.PlaySFX(sfxIndex);
        }
    }

    public void ShootHeld()
    {
        if (canAutoFire == true)
        {
            shotCounter -= Time.deltaTime;
            if (shotCounter <= 0)
            {
                Shoot();
            }
        }
    }

    public void Reload()
    {
        Debug.Log("Reloading");

        remainingAmmo += currentAmmo;

        if (remainingAmmo >= clipSize)
        {
            currentAmmo = clipSize;

            remainingAmmo -= clipSize;
        }
        else
        {
            currentAmmo = remainingAmmo;

            remainingAmmo = 0;
        }

        UIcon.UpdateAmmoText(currentAmmo, remainingAmmo);
    }

    public void GetAmmo()
    {
        // Debug.Log("Ammo Picked Up");

        remainingAmmo += pickupAmount;

        UIcon.UpdateAmmoText(currentAmmo, remainingAmmo);
    }

    public void SetWeapon(int weaponToSet)
    {

        if (previousWeapon != currentWeapon)
        {
            weapons[previousWeapon].currentAmmo = currentAmmo;
            weapons[previousWeapon].remainingAmmo = remainingAmmo;
        }

        range = weapons[weaponToSet].range;
        flareDisplayTime = weapons[weaponToSet].flareDisplayTime;
        canAutoFire = weapons[weaponToSet].canAutoFire;
        timeBetweenShots = weapons[weaponToSet].timeBetweenShots;
        currentAmmo = weapons[weaponToSet].currentAmmo;
        clipSize = weapons[weaponToSet].clipSize;
        remainingAmmo = weapons[weaponToSet].remainingAmmo;
        pickupAmount = weapons[weaponToSet].pickupAmount;
        damagedAmount = weapons[weaponToSet].damagedAmount;

        muzzleFlare = weapons[weaponToSet].muzzleFlare;

        sfxIndex = weapons[weaponToSet].sfxIndex;

        foreach (Weapon w in weapons)
        {
            w.gameObject.SetActive(false);
        }

        weapons[weaponToSet].gameObject.SetActive(true);

        UIcon.UpdateAmmoText(currentAmmo, remainingAmmo);

        previousWeapon = currentWeapon;
    }

    public void NextWeapon()
    {
        currentWeapon++;
        if (currentWeapon >= weapons.Length)
        {
            currentWeapon = 0;
        }

        SetWeapon(currentWeapon);
    }

    public void PreviousWeapon()
    {
        currentWeapon--;
        if (currentWeapon < 0)
        {
            currentWeapon = weapons.Length - 1;
        }

        SetWeapon(currentWeapon);
    }

    public void MeleeAttack()
    {
        meleeAttackCounter = meleeAttackDuration;

        meleeWeapon.SetActive(true);
    }

    public void SecondaryShoot()
    {
        if (isSecondaryShooting)
        {
            return;
        }
        StartCoroutine(DoSecondaryShoot());
    }

    private IEnumerator DoSecondaryShoot()
    {
        isSecondaryShooting = true;

        weapons[currentWeapon].gameObject.SetActive(false);

        float spawnOffset = 0.5f;
        float verticalOffset = -0.3f;

        Vector3 spawnPos = cam.position
            + cam.forward * spawnOffset
            + cam.up * verticalOffset;

        Quaternion rotationOffset = Quaternion.Euler(90f, 0f, 0f);

        float spreadAngle = 8f;

        SpawnStar(spawnPos, cam.forward, rotationOffset);

        Vector3 rightDir = Quaternion.AngleAxis(spreadAngle, cam.up) * cam.forward;
        SpawnStar(spawnPos, rightDir, rotationOffset);

        Vector3 leftDir = Quaternion.AngleAxis(-spreadAngle, cam.up) * cam.forward;
        SpawnStar(spawnPos, leftDir, rotationOffset);

        AudioManager.instance.PlaySFX(2);

        // optional delay so it actually feels like a "swap"
        yield return new WaitForSeconds(0.4f);

        weapons[currentWeapon].gameObject.SetActive(true);
        isSecondaryShooting = false;
    }

    void SpawnStar(Vector3 position, Vector3 direction, Quaternion rotationOffset)
    {
        NinjaStar star = Instantiate(
            ninjaStar,
            position,
            Quaternion.LookRotation(direction) * rotationOffset
        );

        star.SetDirection(direction);
    }

    public void SwordSlash()
    {
        // Debug.Log("Sword Slash!");
        weapons[currentWeapon].gameObject.SetActive(false);
        StartCoroutine(DoSwordSlash());
    }

    private IEnumerator DoSwordSlash()
    {
        

        float spawnOffset = 1f;
        float verticalOffset = -0.1f;

        Vector3 spawnPos = cam.position
            + cam.forward * spawnOffset
            + cam.up * verticalOffset;

        float[] pattern = swordSlashPatterns[swordSlashIndex];
        Quaternion rotationOffset = Quaternion.Euler(pattern[0], pattern[1], pattern[2]);
        SwordSlash slash = Instantiate(
            swordSlash,
            spawnPos,
            Quaternion.LookRotation(cam.forward) * rotationOffset
        );
        // make enemy tags take damage from sword slash
        AudioManager.instance.PlaySFX(1);
        // optional delay between slashes
        //StartCoroutine(DelayNextSlash(0.2f));

        swordSlash.gameObject.SetActive(true);

        swordSlashIndex++;

        if (swordSlashIndex >= swordSlashPatterns.Length)
        {
            swordSlashIndex = 0;
        }

        yield return new WaitForSeconds(0.4f);

        //weapons[currentWeapon].gameObject.SetActive(true);
    }
}
