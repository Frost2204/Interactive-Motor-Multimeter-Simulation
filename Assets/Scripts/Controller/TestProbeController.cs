using Common;
using DefaultNamespace.Model;
using DefaultNamespace.View;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DefaultNamespace.Controller
{
    public class TestProbeController : EntityController
    {
        #region Private Variables
        private WireType redProbeConnected = WireType.NULL;
        private WireType blackProbeConnected = WireType.NULL;
        #endregion Private Variables

        #region Monobehaviour Methods
        private void Update()
        {
            var screen = Touchscreen.current;

            if (screen != null && (screen.primaryTouch.press.isPressed ||
                                   screen.primaryTouch.press.wasReleasedThisFrame))
            {
                GetView<TestProbeView>().HandleTouchInput();
                return;
            }

            if (Mouse.current != null)
            {
                GetView<TestProbeView>().HandleMouseInput();
            }
        }
        #endregion Monobehaviour Methods

        #region Public Methods
        public override void OnGameStart()
        {
            view.SetController(this);

            TestProbeView probeView = GetView<TestProbeView>();

            probeView.RedConnectionChanged -= UpdateRedProbeConnection;
            probeView.RedConnectionChanged += UpdateRedProbeConnection;

            probeView.BlackConnectionChanged -= UpdateBlackProbeConnection;
            probeView.BlackConnectionChanged += UpdateBlackProbeConnection;

            view.OnGameStart();
        }

        public override void OnGameOver()
        {
            view.OnGameOver();
        }

        public void UpdateBlackProbeConnection(WireType wireType)
        {
            blackProbeConnected = wireType;
        }

        public void UpdateRedProbeConnection(WireType wireType)
        {
            redProbeConnected = wireType;
        }
        #endregion Public Methods
    }
}