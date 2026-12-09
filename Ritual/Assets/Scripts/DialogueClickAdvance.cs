using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using Yarn.Unity;

public class DialogueClickAdvance : MonoBehaviour
{
    private DialogueRunner runner;
    private LineAdvancer advancer;
    private readonly List<RaycastResult> hits = new List<RaycastResult>();

    void Awake()
    {
        runner = GetComponent<DialogueRunner>();
        advancer = GetComponentInChildren<LineAdvancer>(true);
    }

    void LateUpdate()
    {
        Mouse mouse = Mouse.current;
        if (mouse == null || !mouse.leftButton.wasPressedThisFrame || Time.timeScale == 0f ||
            !runner.IsDialogueRunning || advancer == null)
        {
            return;
        }

        if (EventSystem.current != null)
        {
            hits.Clear();
            var pointer = new PointerEventData(EventSystem.current) { position = mouse.position.ReadValue() };
            EventSystem.current.RaycastAll(pointer, hits);
            if (hits.Count > 0 && hits[0].gameObject.GetComponentInParent<Selectable>() != null)
            {
                return;
            }
        }

        advancer.OnInputHurryUpLines();
    }
}
