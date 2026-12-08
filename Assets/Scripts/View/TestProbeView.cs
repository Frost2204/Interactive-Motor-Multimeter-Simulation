using System.Collections.Generic;
using Common;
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

        #endregion Inspector Variables

        #region Private Variables

        private Probe selectedProbe;
        private Rigidbody selectedBody;
        private bool wasKinematic;
        private Plane dragPlane;
        private Vector3 dragOffset;
        private bool isDragging;

        private readonly List<RaycastResult> uiRaycastResults = new();

        #endregion Private Variables

        #region Monobehaviour Methods

        private void Update()
        {
            var screen = Touchscreen.current;

            if (screen != null && (screen.primaryTouch.press.isPressed ||
                                   screen.primaryTouch.press.wasReleasedThisFrame))
            {
                HandleTouchInput();
                return;
            }

            if (Mouse.current != null)
            {
                HandleMouseInput();
            }
        }

        #endregion Monobehaviour Methods

        #region Private Methods

        private void HandleTouchInput()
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

        private void HandleMouseInput()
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

        private void TrySelectProbe(Vector2 screenPosition)
        {
            if (mainCamera == null || movementPlane == null)
            {
                return;
            }

            Ray ray = mainCamera.ScreenPointToRay(screenPosition);

            if (!Physics.Raycast(ray, out RaycastHit hit, raycastDistance, probeLayer))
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

            selectedBody = selectedProbe.GetComponent<Rigidbody>();

            if (selectedBody != null)
            {
                wasKinematic = selectedBody.isKinematic;
                selectedBody.isKinematic = true;
            }

            isDragging = true;
            selectedProbe.OnPickUp();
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
            if (selectedProbe != null)
            {
                selectedProbe.OnPickDrop();
            }

            if (selectedBody != null)
            {
                selectedBody.isKinematic = wasKinematic;
            }

            selectedBody = null;
            selectedProbe = null;
            isDragging = false;
        }

        #endregion Private Methods

        #region Public Methods

        public override void OnGameStart()
        {
            ReleaseProbe();
        }

        public override void OnGameOver()
        {
            ReleaseProbe();
        }
        #endregion Public Methods
    }
}