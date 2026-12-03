using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class MenuControllerSupport : MonoBehaviour
{
    [SerializeField] private GameObject firstSelected;

    private GameObject lastSelected;

    void OnEnable()
    {
        // In case we arrived from the game scene paused with a locked cursor
        Time.timeScale = 1f;
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;

        Select(firstSelected);
    }

    void Update()
    {
        EventSystem es = EventSystem.current;
        if (es == null) return;

        if (es.currentSelectedGameObject != null)
        {
            lastSelected = es.currentSelectedGameObject;
            return;
        }

        // Selection was lost (e.g. mouse clicked empty space).
        // Restore it as soon as the player uses the d-pad, stick or arrow keys.
        if (NavigationPressed())
        {
            GameObject target = (lastSelected != null && lastSelected.activeInHierarchy)
                ? lastSelected : firstSelected;
            Select(target);
        }
    }

    // Call this from a button's OnClick when switching panels
    // (e.g. opening Settings -> pass the first slider; closing it -> pass Play).
    public void Select(GameObject target)
    {
        if (target == null || EventSystem.current == null) return;
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(target);
    }

    bool NavigationPressed()
    {
        Gamepad pad = Gamepad.current;
        if (pad != null &&
            (pad.dpad.ReadValue().sqrMagnitude > 0.1f ||
             pad.leftStick.ReadValue().sqrMagnitude > 0.25f))
            return true;

        Keyboard kb = Keyboard.current;
        return kb != null &&
               (kb.upArrowKey.wasPressedThisFrame || kb.downArrowKey.wasPressedThisFrame ||
                kb.leftArrowKey.wasPressedThisFrame || kb.rightArrowKey.wasPressedThisFrame);
    }
}