using System.Collections;
using UnityEngine;
using UnityEngine.Rendering.Universal;

public class TopDownPlayerController : MonoBehaviour
{

    [Header("References")]
    [SerializeField] private GameObject feet;
    [SerializeField] private GameObject body;
    [SerializeField] private GameObject flashlightObject;  // Reference to flashlight visual
    [SerializeField] private GameObject gunObject;         // Reference to gun visual

    private Animator? feetAnimator;
    private Animator? bodyAnimator;  // Optional: if body has different animations per item

    [Header("Animations")]
    private int anim_Shoot = Animator.StringToHash("PistolShoot");
    private float shootDur = 0f;
    private int anim_Reload = Animator.StringToHash("PistolReload");
    private float reloadDur = 0f;


    [Header("Movement")]
    public float moveSpeed = 5f;
    private Rigidbody2D rb;
    private Vector2 limit = new Vector2(0.01f, 0.01f);

    Vector2 movement;


    public static TopDownPlayerController Instance { get; private set; }
    // Item system
    public enum EquippedItem
    {

        Flashlight = 0,
        Pistol = 1,
    }

    [Header("Equipment")]
    [SerializeField] private EquippedItem currentItem = EquippedItem.Flashlight;


    private void Awake()
    {
        // Singleton pattern
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        //Animation setup
        feetAnimator = feet.GetComponent<Animator>();
        bodyAnimator = body.GetComponent<Animator>();  // Optional

        shootDur = GetClipLength("PistolShoot");
        reloadDur = GetClipLength("PistolReload");


        // Initialize equipment state
        UpdateEquipmentVisuals();
    }

    void Update()
    {
        movement.x = Input.GetAxisRaw("Horizontal");
        movement.y = Input.GetAxisRaw("Vertical");
        movement = movement.normalized;

        // Handle item switching input
        HandleItemSwitching();

        // ---------- FEET ROTATION (MOVEMENT) ----------
        RotateFeetToMovement();

        // Animations
        UpdateAnimations();

        // Handle item-specific actions
        HandleItemActions();
    }

    void FixedUpdate()
    {
        rb.linearVelocity = movement * moveSpeed * Time.fixedDeltaTime;
    }

    void HandleItemSwitching()
    {
        // Example: Use number keys to switch items
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            EquipItem(EquippedItem.Flashlight);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            EquipItem(EquippedItem.Pistol);
        }

        // Alternative: Scroll wheel to cycle through items
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        if (scroll > 0f)
        {
            CycleItem(1);
        }
        else if (scroll < 0f)
        {
            CycleItem(-1);
        }

    }

    void EquipItem(EquippedItem item)
    {
        currentItem = item;
        UpdateEquipmentVisuals();

        Debug.Log($"Equipped: {currentItem}");
    }

    void CycleItem(int direction)
    {
        int itemCount = System.Enum.GetValues(typeof(EquippedItem)).Length;
        int currentIndex = (int)currentItem;
        currentIndex = (currentIndex + direction + itemCount) % itemCount;
        EquipItem((EquippedItem)currentIndex);
    }

    void UpdateEquipmentVisuals()
    {
        // Hide all items first
        if (flashlightObject != null) flashlightObject.SetActive(false);
        if (gunObject != null) gunObject.SetActive(false);

        // Show the equipped item
        switch (currentItem)
        {
            case EquippedItem.Flashlight:
                // Nothing equipped - maybe show empty hands animation
                if (bodyAnimator != null)
                    bodyAnimator.SetInteger("EquippedItem", 0);
                if (flashlightObject != null)
                    flashlightObject.SetActive(true);
                break;
            case EquippedItem.Pistol:
                if (gunObject != null)
                    gunObject.SetActive(true);
                if (bodyAnimator != null)
                    bodyAnimator.SetInteger("EquippedItem", 1);
                break;
        }
    }

    void HandleItemActions()
    {
        switch (currentItem)
        {
           
            case EquippedItem.Flashlight:
                body.GetComponentInChildren<Light2D>().enabled = true;
                HandleFlashlightActions();
                break;

            case EquippedItem.Pistol:
                HandlePistolActions();
                body.GetComponentInChildren<Light2D>().enabled = false;
                break;
        }
    }

    void HandleFlashlightActions()
    {
        // Toggle flashlight on/off with left mouse button or specific key
        if (Input.GetMouseButtonDown(0) || Input.GetKeyDown(KeyCode.F))
        {
            ToggleFlashlight();
        }
        // Aim flashlight towards mouse
        AimTowardsMouse(flashlightObject);
    }

    void HandlePistolActions()
    {
        // Aim gun towards mouse
        AimTowardsMouse(gunObject);

        // Shoot with left mouse button
        if (Input.GetMouseButtonDown(0))
        {
            Shoot();
        }

        // Reload with R key
        if (Input.GetKeyDown(KeyCode.R))
        {
            Reload();
        }
    }

    void ToggleFlashlight()
    {
        /*        // Get the Light2D component (or regular Light) and toggle it
                if (flashlightObject != null)
                {
                    var light = flashlightObject.GetComponentInChildren<UnityEngine.Rendering.Universal.Light2D>();
                    if (light != null)
                    {
                        light.enabled = !light.enabled;
                        Debug.Log($"Flashlight: {(light.enabled ? "ON" : "OFF")}");
                    }
                }*/
        Debug.Log("flashLightToggle");

    }

    void AimTowardsMouse(GameObject itemObject)
    {
        if (itemObject == null) return;

        Vector3 mousePos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = (mousePos - transform.position).normalized;
        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;

/*        itemObject.transform.rotation = Quaternion.Euler(0f, 0f, angle);
*/
        // Also rotate body towards mouse if you want
        if (body != null)
        {
            body.transform.rotation = Quaternion.Euler(0f, 0f, angle);
        }
    }

    public bool isPistolInHand()
    {
        return currentItem == EquippedItem.Pistol;
    }
    void Shoot()
    {
        Debug.Log("BANG!");

        StartCoroutine(ShootCo(shootDur));
        // Add your shooting logic here:
        // - Instantiate bullet
        // - Play sound
        // - Muzzle flash
        // - Reduce ammo
    }
    
    void Reload()
    {
        Debug.Log("Reloading...");
        StartCoroutine(ReloadCo(reloadDur));
        // Add reload logic here
    }

    //GET ANIMATION LENGTHS FOR BODY
    private float GetClipLength(string clipName)
    {
        RuntimeAnimatorController ac = bodyAnimator.runtimeAnimatorController;
        foreach (AnimationClip clip in ac.animationClips)
        {
            if (clip.name == clipName)
                return clip.length;
        }
        return 0f;
    }
    void UpdateAnimations()
    {
        bool isMoving = Mathf.Abs(rb.linearVelocity.x) > limit.x ||
                        Mathf.Abs(rb.linearVelocity.y) > limit.y;

        feetAnimator.SetBool("isRunning", isMoving);

        // Optional: Set body animation based on movement AND equipped item
        if (bodyAnimator != null)
        {
            bodyAnimator.SetBool("IsMoving", isMoving);
        }
    }

    void RotateFeetToMovement()
    {
        if (feet == null) return;
        if (movement.sqrMagnitude < 0.01f)
            return;

        float angle = Mathf.Atan2(movement.y, movement.x) * Mathf.Rad2Deg;
        feet.transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    // Public getter for other scripts to check equipped item
    public EquippedItem GetCurrentItem()
    {
        return currentItem;
    }


    private IEnumerator ShootCo(float time)
    {
        bodyAnimator.SetTrigger("Shoot");
        Debug.Log(time);
        yield return new WaitForSeconds(time+0.1f);
        bodyAnimator.ResetTrigger("Shoot");

    }
    private IEnumerator ReloadCo(float time)
    {
        bodyAnimator.SetTrigger("Reload");
        yield return new WaitForSeconds(time+0.1f);
        bodyAnimator.ResetTrigger("Reload");

    }
}