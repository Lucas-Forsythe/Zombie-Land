using UnityEngine;
using UnityEngine.InputSystem;
public class AssaultRifle : MonoBehaviour
{
    // Reference to the PlayerInput component.
    private UnityEngine.InputSystem.PlayerInput playerInput;

    // Runs when the script instance is being loaded.
    void Awake()
    {
        // Automatically searches the GameObject this script is on for the PlayerInput component.
        playerInput = GetComponent<UnityEngine.InputSystem.PlayerInput>();

        // Checks if the LineRenderer component is assigned.
        if (laserTracer != null)
        {
            // Turns the LineRenderer completely off on launch.
            laserTracer.enabled = false;
        }
    }

    [Header("Weapon Settings")]
    // Damage dealt per bullet.
    public int gunDamage = 15;
    // Faster cooldown between shots fired for automatic fire.
    public float fireRate = 0.1f;
    // Bullet travel distance.
    public float gunRange = 100f;
    // Cooldown tracking.
    private float nextFireTime = 0f;

    [Header("Raycast Settings")]
    // Filters the raycast to only detect objects on the Enemy layer.
    public LayerMask enemyLayer;

    [Header("References and Effects")]
    // Where the bullet visual starts.
    public Transform barrelTip;
    // The visual bullet trail.
    public LineRenderer laserTracer;
    // How long the bullet's trail stays visible.
    public float laserDuration = 0.05f;

    // Reference to the physical bullet model prefab.
    public GameObject bulletPrefab;
    // Speed applied to the spawned bullet rigidbody.
    public float bulletSpeed = 50f;

    [Header("Gun Audio")]
    public AudioSource gunAudioSource;
    public AudioClip gunShotSound;
    [Range(0f, 1f)]
    public float soundVolume = 2f;

    // Update is called once per frame.
    private void Update()
    {
        // Safety check.
        if (playerInput == null) return;

        // Checks if the Shoot button is currently being held down for automatic fire.
        if (playerInput.actions["Shoot"].IsPressed())
        {
            // Checks if the fire rate cooldown has passed.
            if (Time.time >= nextFireTime)
            {
                // Updates cooldown for the next shot.
                nextFireTime = Time.time + fireRate;

                // Fires the rifle.
                Shoot();
            }
        }
    }

    // Handles spawning visuals, raycasting, and dealing damage.
    void Shoot()
    {
        if (bulletPrefab == null || barrelTip == null)
        {
            Debug.LogWarning("Assign Bullet Prefab and Barrel Tip.");
            return;
        }

        // Plays the gunshot sound.
        if (gunAudioSource != null && gunShotSound != null)
        {
            gunAudioSource.PlayOneShot(gunShotSound, soundVolume);
        }

        GameObject bullet = Instantiate(
            bulletPrefab,
            barrelTip.position,
            barrelTip.rotation
        );

        // Uses the damage value from this gun.
        Bullet bulletScript = bullet.GetComponent<Bullet>();

        if (bulletScript != null)
        {
            bulletScript.damage = gunDamage;
        }

        Rigidbody bulletRb = bullet.GetComponent<Rigidbody>();

        if (bulletRb != null)
        {
            bulletRb.linearVelocity = barrelTip.forward * bulletSpeed;
        }
        else
        {
            Debug.LogError("The bullet prefab needs a Rigidbody on its main object.");
            Destroy(bullet);
        }



        // Handles turning the tracer line on and off.
        //System.Collections.IEnumerator RenderTracer()
        //{
        //    // Turns the visual line on.
        //    laserTracer.enabled = true;

        //    // Waits for the set duration.
        //    yield return new WaitForSeconds(laserDuration);

        //    // Turns the visual line off.
        //    laserTracer.enabled = false;
        //}

    }
}
