using System;
using Common;
using DefaultNamespace.Model;
using DefaultNamespace.View;
using UnityEngine.InputSystem;

namespace DefaultNamespace.Controller
{
    public class TestProbeController : EntityController
    {
        #region Events
        public event Action<WireType, WireType> ProbeConnectionChanged;
        #endregion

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

            probeView.RedConnectionChanged -= OnRedConnectionChanged;
            probeView.RedConnectionChanged += OnRedConnectionChanged;

            probeView.BlackConnectionChanged -= OnBlackConnectionChanged;
            probeView.BlackConnectionChanged += OnBlackConnectionChanged;

            view.OnGameStart();
        }

        public override void OnGameOver()
        {
            TestProbeView probeView = GetView<TestProbeView>();

            probeView.RedConnectionChanged -= OnRedConnectionChanged;
            probeView.BlackConnectionChanged -= OnBlackConnectionChanged;

            view.OnGameOver();
        }

        private void OnRedConnectionChanged(WireType wireType)
        {
            redProbeConnected = wireType;
            NotifyConnectionChanged();
        }

        private void OnBlackConnectionChanged(WireType wireType)
        {
            blackProbeConnected = wireType;
            NotifyConnectionChanged();
        }

        private void NotifyConnectionChanged()
        {
            ProbeConnectionChanged?.Invoke(redProbeConnected, blackProbeConnected);
            GetGameController<GameController>().OnProbeConnectionChanged(redProbeConnected, blackProbeConnected);
        }
        #endregion Public Methods
    }
}