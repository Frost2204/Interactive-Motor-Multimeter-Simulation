using System;
using Common;
using UnityEngine;

namespace DefaultNamespace.Controller
{
    public class GameController : EntityController
    {
        #region Inspector Variables
        [SerializeField] private TestProbeController testProbeController;
        [SerializeField] private NotepadAndReadingController notepadAndReadingController;

        #endregion Inspector Variables

        #region Public Variables
        #endregion Public Variables

        #region Private Variables
        #endregion Private Variables

        #region Monobehaviour Methods
        private void Start()
        {
            OnGameStart();
        }
        #endregion Monobehaviour Methods

        #region Private Methods
        #endregion Private Methods

        #region Public Methods
        public override void OnGameStart()
        {
            view.SetController(this);
            view.OnGameStart();

            testProbeController.SetHubController(this);
            testProbeController.OnGameStart();

            notepadAndReadingController.SetHubController(this);
            notepadAndReadingController.OnGameStart();
        }

        public override void OnGameOver() { }
        #endregion Public Methods
    }
}
