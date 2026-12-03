using UnityEngine;
using UnityEngine.InputSystem;

public class WeaponSwitch : MonoBehaviour
{
    // Reference to the PlayerInput component on the Player.
    private UnityEngine.InputSystem.PlayerInput playerInput;

    [Header("Weapon Scripts")]
    // Reference to the Revolver script on the Player.
    public Revolver revolverScript;
    // Reference to the AssaultRifle script on the Player.
    public AssaultRifle assaultRifleScript;
    // Reference to the Melee script on the Player.
    public Melee meleeScript;
    // Reference to the HeavyWeapon script on the SledgeHammer object.
    public HeavyWeapon heavyWeaponScript;

    [Header("Weapon Models")]
    // Reference to the Pistol_l object under Main Camera.
    public GameObject revolverObject;
    // Reference to the Assault Rifle 3D object under Main Camera.
    public GameObject assaultRifleObject;
    // Reference to the Knife 3D object under Main Camera.
    public GameObject knifeObject;

    // Tracks whether the one-handed Revolver is currently equipped.
    private bool isRevolverOut = false;
    // Tracks whether the one-handed Knife is currently equipped.
    private bool isKnifeOut = false;

    // Runs when the script instance is loaded.
    void Awake()
    {
        // Grabs the PlayerInput component attached to the Player.
        playerInput = GetComponent<UnityEngine.InputSystem.PlayerInput>();
    }

    // Runs before the first frame update.
    void Start()
    {
        // Equips the Revolver by default when the game launches.
        EquipRevolver();
    }

    // Runs once per frame to check the Input Action Asset triggers.
    void Update()
    {
        // Safety check if PlayerInput is missing.
        if (playerInput == null) return;

        // Checks if Up Arrow or D-Pad Up was pressed.
        if (playerInput.actions["EquipAR"].triggered)
        {
            EquipAssaultRifle();
        }
        // Checks if Down Arrow or D-Pad Down was pressed.
        else if (playerInput.actions["EquipRevolver"].triggered)
        {
            EquipRevolver();
        }
        // Checks if Left Arrow or D-Pad Left was pressed.
        else if (playerInput.actions["EquipKnife"].triggered)
        {
            EquipKnife();
        }
        // Checks if Right Arrow or D-Pad Right was pressed.
        else if (playerInput.actions["EquipHeavy"].triggered)
        {
            // Only equips the SledgeHammer if it has been unlocked via pickup.
            if (heavyWeaponScript != null && heavyWeaponScript.isUnlocked)
            {
                EquipSledgeHammer();
            }
            else
            {
                // Alerts the console that the SledgeHammer hasn't been collected yet.
                Debug.Log("SledgeHammer is locked! Pick it up in the scene first.");
            }
        }
    }

    // Equips the two-handed Assault Rifle and puts away all other weapons.
    public void EquipAssaultRifle()
    {
        // Resets both one-handed weapon states.
        isRevolverOut = false;
        isKnifeOut = false;

        // Turns everything off before enabling the rifle.
        SetAllWeaponsInactive();

        // Enables the AssaultRifle script.
        if (assaultRifleScript != null) assaultRifleScript.enabled = true;
        // Shows the Assault Rifle 3D model.
        if (assaultRifleObject != null) assaultRifleObject.SetActive(true);

        Debug.Log("Equipped: Assault Rifle (Two-Handed)");
    }

    // Toggles the Revolver on or off while preserving the Knife's current state.
    public void EquipRevolver()
    {
        // Flips the Revolver state.
        isRevolverOut = !isRevolverOut;

        // Refreshes the active one-handed weapons and puts away any two-handed weapons.
        UpdateOneHandedWeapons();
    }

    // Toggles the Knife on or off while preserving the Revolver's current state.
    public void EquipKnife()
    {
        // Flips the Knife state.
        isKnifeOut = !isKnifeOut;

        // Refreshes the active one-handed weapons and puts away any two-handed weapons.
        UpdateOneHandedWeapons();
    }

    // Helper method that applies the current states of the Revolver and Knife.
    private void UpdateOneHandedWeapons()
    {
        // Clears all weapons first so any two-handed weapons are put away.
        SetAllWeaponsInactive();

        // Enables the Revolver script and model if its state is true.
        if (isRevolverOut)
        {
            if (revolverScript != null) revolverScript.enabled = true;
            if (revolverObject != null) revolverObject.SetActive(true);
        }

        // Enables the Knife script and model if its state is true.
        if (isKnifeOut)
        {
            if (meleeScript != null) meleeScript.enabled = true;
            if (knifeObject != null) knifeObject.SetActive(true);
        }

        // Logs the exact current loadout to the console.
        if (isRevolverOut && isKnifeOut)
        {
            Debug.Log("Equipped: Revolver + Knife (Dual-Wield)");
        }
        else if (isRevolverOut)
        {
            Debug.Log("Equipped: Revolver");
        }
        else if (isKnifeOut)
        {
            Debug.Log("Equipped: Knife");
        }
        else
        {
            Debug.Log("Equipped: Unarmed (All one-handed weapons put away)");
        }
    }

    // Equips the two-handed SledgeHammer and puts away all other weapons.
    public void EquipSledgeHammer()
    {
        // Resets both one-handed weapon states.
        isRevolverOut = false;
        isKnifeOut = false;

        // Turns everything off before enabling the SledgeHammer.
        SetAllWeaponsInactive();

        // Enables the HeavyWeapon script while keeping its GameObject active for pickups.
        if (heavyWeaponScript != null) heavyWeaponScript.enabled = true;

        Debug.Log("Equipped: SledgeHammer (Two-Handed)");
    }

    // Helper method that turns off all weapon scripts and hides all weapon models.
    private void SetAllWeaponsInactive()
    {
        // Disables all four weapon scripts.
        if (revolverScript != null) revolverScript.enabled = false;
        if (assaultRifleScript != null) assaultRifleScript.enabled = false;
        if (meleeScript != null) meleeScript.enabled = false;
        if (heavyWeaponScript != null) heavyWeaponScript.enabled = false;

        // Hides the visual weapon models.
        if (revolverObject != null) revolverObject.SetActive(false);
        if (assaultRifleObject != null) assaultRifleObject.SetActive(false);
        if (knifeObject != null) knifeObject.SetActive(false);
    }
}
