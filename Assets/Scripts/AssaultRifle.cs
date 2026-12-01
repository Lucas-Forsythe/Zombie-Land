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
        // Spawns the bullet prefab at the barrel tip.
        GameObject bullet = Instantiate(bulletPrefab, barrelTip.position, barrelTip.rotation);

        // Grabs the Rigidbody from the spawned bullet.
        Rigidbody bulletRb = bullet.GetComponent<Rigidbody>();

        // Checks if the Rigidbody exists.
        if (bulletRb != null)
        {
            // Launches the bullet forward.
            bulletRb.linearVelocity = barrelTip.forward * bulletSpeed;
        }

        // Starts the coroutine to flash the LineRenderer.
        StartCoroutine(RenderTracer());

        // Variable to hold hit information.
        RaycastHit hit;

        // Places the bullet trail starting point at the tip of the barrel.
        laserTracer.SetPosition(0, barrelTip.position);

        // Performs the raycast calculation filtered by the enemy layer.
        if (Physics.Raycast(barrelTip.position, barrelTip.forward, out hit, gunRange, enemyLayer))
        {
            // Logs the name of the enemy hit.
            Debug.Log("Assault Rifle hit " + hit.collider.name);

            // Looks for the EnemyHP component on the target or its parent.
            EnemyHP targetHP = hit.collider.GetComponentInParent<EnemyHP>();

            // Checks if EnemyHP was found.
            if (targetHP != null)
            {
                // Applies damage to the enemy.
                targetHP.TakeDamage(gunDamage);
            }

            // Ends the bullet trail at the impact point.
            laserTracer.SetPosition(1, hit.point);
        }
        else
        {
            // Calculates a point straight ahead at max range.
            Vector3 missPoint = barrelTip.position + (barrelTip.forward * gunRange);

            // Extends the tracer to the max distance.
            laserTracer.SetPosition(1, missPoint);
        }
    }

    // Handles turning the tracer line on and off.
    System.Collections.IEnumerator RenderTracer()
    {
        // Turns the visual line on.
        laserTracer.enabled = true;

        // Waits for the set duration.
        yield return new WaitForSeconds(laserDuration);

        // Turns the visual line off.
        laserTracer.enabled = false;
    }
}
