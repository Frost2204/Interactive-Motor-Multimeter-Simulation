using Common;
using DefaultNamespace.View;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DefaultNamespace.Controller
{
    public class TestProbeController : EntityController
    {
        #region Inspector Variables
        #endregion Inspector Variables

        #region Public Variables
        #endregion Public Variables

        #region Private Variables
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

        #region Private Methods
        #endregion Private Methods

        #region Public Methods
        public override void OnGameStart()
        {
            view.SetController(this);
            view.OnGameStart();
        }

        public override void OnGameOver() { }
        #endregion Public Methods
    }
}
