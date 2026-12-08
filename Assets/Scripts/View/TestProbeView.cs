using System;
using System.Collections.Generic;
using Common;
using DefaultNamespace.Model;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

namespace DefaultNamespace.View
{
    public class TestProbeView : EntityView
    {
        #region Inspector Variables

        [SerializeField] private Camera mainCamera;
        [SerializeField] private LayerMask probeLayer;
        [SerializeField] private Transform movementPlane;
        [SerializeField] private float movementSpeed = 15f;
        [SerializeField] private float raycastDistance = 100f;
        [SerializeField] private float planeGap = 0.1f;

        [Header("Movement Limits")]
        [SerializeField] private float minX = -5f;
        [SerializeField] private float maxX = 5f;
        [SerializeField] private float minY = -1.9f;
        [SerializeField] private float maxY = 3f;

        [Header("Probes")]
        [SerializeField] private Probe redProbe;
        [SerializeField] private Probe blackProbe;

        #endregion Inspector Variables

        #region Events

        public event Action<WireType> RedConnectionChanged;
        public event Action<WireType> BlackConnectionChanged;

        #endregion Events

        #region Private Variables

        private Probe selectedProbe;
        private Rigidbody selectedBody;
        private bool wasKinematic;
        private Plane dragPlane;
        private Vector3 dragOffset;
        private bool isDragging;

        private readonly List<RaycastResult> uiRaycastResults = new();

        #endregion Private Variables

        #region Private Methods

        private void TrySelectProbe(Vector2 screenPosition)
        {
            if (mainCamera == null || movementPlane == null)
            {
                return;
            }

            Ray ray = mainCamera.ScreenPointToRay(screenPosition);

            if (!Physics.Raycast(ray, out RaycastHit hit, raycastDistance, probeLayer, QueryTriggerInteraction.Collide))
            {
                return;
            }

            Probe probe = hit.collider.GetComponentInParent<Probe>();

            if (probe == null)
            {
                return;
            }

            selectedProbe = probe;

            Vector3 normal = movementPlane.forward;

            if (Vector3.Dot(mainCamera.transform.position - movementPlane.position, normal) < 0f)
            {
                normal = -normal;
            }

            dragPlane = new Plane(normal, movementPlane.position + normal * planeGap);

            dragOffset = Vector3.ProjectOnPlane(selectedProbe.transform.position - hit.point, normal);

            selectedProbe.OnPickUp();
            NotifyConnection(selectedProbe);

            selectedBody = selectedProbe.GetComponent<Rigidbody>();

            if (selectedBody != null)
            {
                wasKinematic = selectedBody.isKinematic;
                selectedBody.isKinematic = true;
            }

            isDragging = true;
        }

        private void MoveSelectedProbe(Vector2 screenPosition)
        {
            if (selectedProbe == null)
            {
                ReleaseProbe();
                return;
            }

            Ray ray = mainCamera.ScreenPointToRay(screenPosition);

            if (!dragPlane.Raycast(ray, out float distance))
            {
                return;
            }

            Vector3 targetPosition = ray.GetPoint(distance) + dragOffset;

            targetPosition.x = Mathf.Clamp(targetPosition.x, minX, maxX);
            targetPosition.y = Mathf.Clamp(targetPosition.y, minY, maxY);

            selectedProbe.transform.position = Vector3.Lerp(
                selectedProbe.transform.position,
                targetPosition,
                movementSpeed * Time.deltaTime
            );
        }

        private bool IsTouchOverUI(Vector2 screenPosition)
        {
            if (EventSystem.current == null)
            {
                return false;
            }

            var eventData = new PointerEventData(EventSystem.current)
            {
                position = screenPosition
            };

            uiRaycastResults.Clear();
            EventSystem.current.RaycastAll(eventData, uiRaycastResults);

            foreach (RaycastResult result in uiRaycastResults)
            {
                if (result.module is UnityEngine.UI.GraphicRaycaster)
                {
                    return true;
                }
            }

            return false;
        }

        private bool IsMouseOverUI()
        {
            return EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
        }

        private void ReleaseProbe()
        {
            if (selectedBody != null)
            {
                selectedBody.isKinematic = wasKinematic;
            }

            if (selectedProbe != null)
            {
                selectedProbe.OnPickDrop();
                NotifyConnection(selectedProbe);
            }

            selectedBody = null;
            selectedProbe = null;
            isDragging = false;
        }

        private void NotifyConnection(Probe probe)
        {
            if (probe == null)
            {
                return;
            }

            WireType wireType = probe.GetConnectedWireType();

            if (probe == redProbe)
            {
                RedConnectionChanged?.Invoke(wireType);
            }
            else if (probe == blackProbe)
            {
                BlackConnectionChanged?.Invoke(wireType);
            }
        }

        #endregion Private Methods

        #region Public Methods

        public void HandleTouchInput()
        {
            var touch = Touchscreen.current.primaryTouch;
            Vector2 position = touch.position.ReadValue();

            if (touch.press.wasPressedThisFrame && !isDragging && !IsTouchOverUI(position))
            {
                TrySelectProbe(position);
            }

            if (!isDragging)
            {
                return;
            }

            MoveSelectedProbe(position);

            if (touch.press.wasReleasedThisFrame)
            {
                ReleaseProbe();
            }
        }

        public void HandleMouseInput()
        {
            var mouse = Mouse.current;
            Vector2 position = mouse.position.ReadValue();

            if (mouse.leftButton.wasPressedThisFrame && !isDragging && !IsMouseOverUI())
            {
                TrySelectProbe(position);
            }

            if (!isDragging)
            {
                return;
            }

            if (mouse.leftButton.isPressed)
            {
                MoveSelectedProbe(position);
            }
            else
            {
                ReleaseProbe();
            }
        }

        public override void OnGameStart()
        {
            ReleaseProbe();
            NotifyConnection(redProbe);
            NotifyConnection(blackProbe);
        }

        public override void OnGameOver()
        {
            ReleaseProbe();
        }

        #endregion Public Methods
    }
}