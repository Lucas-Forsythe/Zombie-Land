using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class SelectOnEnable : MonoBehaviour
{
    [SerializeField] private GameObject target;

    void OnEnable()
    {
        StartCoroutine(SelectNextFrame());
    }

    IEnumerator SelectNextFrame()
    {
        // Wait a frame so the panel is fully active before selecting
        yield return null;

        if (EventSystem.current == null || target == null) yield break;
        EventSystem.current.SetSelectedGameObject(null);
        EventSystem.current.SetSelectedGameObject(target);
    }
}