using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public static PlayerController instance;

    private void Awake()
    {
        instance = this;
    }

    public CharacterController charCon;
    public float moveSpeed;

    public InputActionReference moveAction;

    private Vector3 currentMovement;

    public InputActionReference lookAction;
    private Vector2 rotStore;
    public float lookSpeed;

    public Camera theCam;

    public float minViewAngle, maxViewAngle;

    public InputActionReference jumpAction;
    public float jumpPower;
    public float gravityModifier = 4f;

    public float runSpeed;
    public InputActionReference sprintAction;

    public float camZoomNormal, camZoomOut, camZoomSpeed;

    public WeaponsController weaponCon;
    public InputActionReference shootAction;

    public InputActionReference reloadAction;

    public bool isDead;

    public InputActionReference nextWeapon, prevWeapon;

    public int jumpCount = 2;
    private int jumpCounter = 0;

    // 🔥 MELEE DASH
    public InputActionReference meleeAction;
    public float meleeDashSpeed = 200f;
    public float meleeDashDuration = 0.25f;

    private float meleeDashCounter;
    private Vector3 meleeDashDirection;
    public float dashSharpness = 6f;

    //public float meleeCooldown = 0.8f;
    //private float meleeCooldownTimer;

    // Ninja star throw
    public InputActionReference secondaryShootAction;

    // Sword slash
    public InputActionReference swordSlashAction;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    // Update is called once per frame
    void Update()
    {
        if (isDead == true || Time.timeScale == 0f)
        {
            return;
        }

        float yStore = currentMovement.y;

        //if (meleeCooldownTimer > 0f)
        //{
        //    meleeCooldownTimer -= Time.deltaTime;
        //}

        // 🔥 DASH OVERRIDES EVERYTHING
        if (meleeDashCounter > 0)
        {
            meleeDashCounter -= Time.deltaTime;

            float progress = 1f - (meleeDashCounter / meleeDashDuration);

            // Exponential falloff (feels punchy)
            float speed = meleeDashSpeed * Mathf.Exp(-dashSharpness * progress);

            currentMovement = meleeDashDirection * speed;

            // Preserve vertical movement (important!)
            currentMovement.y = yStore + (Physics.gravity.y * Time.deltaTime * gravityModifier);

            // 🔥 Strong FOV punch
            theCam.fieldOfView = Mathf.Lerp(
                theCam.fieldOfView,
                camZoomOut + 10f, // extra dramatic zoom
                camZoomSpeed * 2f * Time.deltaTime
            );

            charCon.Move(currentMovement * Time.deltaTime);
            return; // 🚫 skip normal movement during dash
        }

        Vector2 moveInput = moveAction.action.ReadValue<Vector2>();

        // Debug.Log(moveInput);

        // currentMovement = new Vector3(moveInput.x * moveSpeed, 0f, moveInput.y * moveSpeed);

        Vector3 moveForward = transform.forward * moveInput.y;
        Vector3 moveSideways = transform.right * moveInput.x;

        // handle sprinting
        if (sprintAction.action.IsPressed())
        {
            currentMovement = (moveForward + moveSideways) * runSpeed;

            if (currentMovement != Vector3.zero)
            {
                theCam.fieldOfView = Mathf.Lerp(theCam.fieldOfView, camZoomOut, camZoomSpeed * Time.deltaTime);
            }
        }
        else
        {
            currentMovement = (moveForward + moveSideways) * moveSpeed;

            theCam.fieldOfView = Mathf.Lerp(theCam.fieldOfView, camZoomNormal, camZoomSpeed * Time.deltaTime);
        }

        // handle gravity
        if (charCon.isGrounded == true)
        {
            yStore = 0f;
        }

        currentMovement.y += yStore + (Physics.gravity.y * Time.deltaTime * gravityModifier);

        // handle jumping
        if (jumpAction.action.WasPressedThisFrame() && (charCon.isGrounded == true || jumpCounter < jumpCount))
        {
            currentMovement.y = jumpPower;
            jumpCounter++;

            AudioManager.instance.PlaySFX(8);
        }

        if (jumpCounter >= jumpCount && charCon.isGrounded == true)
        {
            jumpCounter = 0;
        }

        charCon.Move(currentMovement * Time.deltaTime);

        // handle looking around
        Vector2 lookInput = lookAction.action.ReadValue<Vector2>();
        lookInput.y = -lookInput.y;

        rotStore = rotStore + (lookInput * lookSpeed * Time.deltaTime);

        // handle looking around with mouse and controller
        //Vector2 lookInput = lookAction.action.ReadValue<Vector2>();

        //lookInput.y = -lookInput.y;

        //bool isMouse = lookAction.action.activeControl.device.name.Contains("Mouse");

        //float multiplier = isMouse ? 1f : Time.deltaTime;

        //rotStore += lookInput * lookSpeed * multiplier;



        rotStore.y = Mathf.Clamp(rotStore.y, minViewAngle, maxViewAngle);

        transform.rotation = Quaternion.Euler(0f, rotStore.x, 0f);
        theCam.transform.localRotation = Quaternion.Euler(rotStore.y, 0f, 0f);

        // handle shooting
        if (shootAction.action.WasPressedThisFrame())
        {
            weaponCon.Shoot();
        }

        if (shootAction.action.IsPressed())
        {
            weaponCon.ShootHeld();
        }

        if (reloadAction.action.WasPressedThisFrame())
        {
            weaponCon.Reload();
        }

        if (nextWeapon.action.WasPressedThisFrame())
        {
            weaponCon.NextWeapon();
        }

        if (prevWeapon.action.WasPressedThisFrame())
        {
            weaponCon.PreviousWeapon();
        }

        // handle melee attack
        if (meleeAction.action.IsPressed())
        {
            //meleeCooldownTimer = meleeCooldown;
            // Dash forward based on camera direction (feels best)
            meleeDashDirection = theCam.transform.forward;
            meleeDashDirection.y = 0f; // keep movement flat

            weaponCon.MeleeAttack();
        }

        // 🔥 MELEE TRIGGER
        if (meleeAction.action.WasPressedThisFrame())
        {
            //meleeCooldownTimer = meleeCooldown;
            meleeDashCounter = meleeDashDuration;

            meleeDashDirection = theCam.transform.forward;
            meleeDashDirection.y = 0f;
            meleeDashDirection.Normalize();

            weaponCon.MeleeAttack();
            AudioManager.instance.PlaySFX(1);
        }

        // handle secondary shoot (ninja star throw)
        if (secondaryShootAction.action.WasPressedThisFrame())
        {
            Debug.Log("Secondary shoot triggered!");
             weaponCon.SecondaryShoot();
        }

        // handle sword slash
        if (swordSlashAction.action.WasPressedThisFrame() && !meleeAction.action.WasPressedThisFrame() && !meleeAction.action.IsPressed())
        {
            Debug.Log("Sword slash triggered!");
            weaponCon.SwordSlash();
        }
    }
}
