using System;
using UnityEngine;
using System.Collections;

public class toggleLeg : MonoBehaviour
{
    public GameObject targetObject;
    public Transform playerHead;

    public float forwardDistance = 1.5f;
    public float verticalOffset = 0.8f;

    bool _visible = false;

    void OnEnable()
    {
        // Subscribe to the InputController event just like UIManager
        InputController.Instance.OnShowLegPressed += ToggleLegVisibility;

        // Start with leg hidden
        if (targetObject != null)
        {
            targetObject.SetActive(false);
        }
    }

    void OnDisable()
    {
        // Unsubscribe to prevent memory leaks
        if (InputController.Instance != null)
        {
            InputController.Instance.OnShowLegPressed -= ToggleLegVisibility;
        }
    }

    void ToggleLegVisibility()
    {
        if (targetObject == null) return;

        if (_visible)
        {
            // Hide the leg
            targetObject.SetActive(false);
            _visible = false;
        }
        else
        {
            // Show the leg
            PositionLegInFrontOfPlayer();
            targetObject.SetActive(true);
            _visible = true;
        }
    }

    void PositionLegInFrontOfPlayer()
    {
        if (playerHead != null && targetObject != null)
        {
            Vector3 forward = playerHead.forward;
            forward.y = 0;
            forward.Normalize();

            Vector3 newPosition = playerHead.position + forward * forwardDistance + Vector3.up * verticalOffset;
            targetObject.transform.position = newPosition;

            // Fix the rotation - make it face the player but keep upright
            //Vector3 directionToPlayer = playerHead.position - newPosition;
            //directionToPlayer.y = 0; // Keep it horizontal

            //if (directionToPlayer != Vector3.zero)
            //{
            //    targetObject.transform.rotation = Quaternion.LookRotation(-directionToPlayer);
            //}
        }
    }

    void Start() { PositionLegInFrontOfPlayer(); }
}