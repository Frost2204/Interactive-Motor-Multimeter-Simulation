using Common;
using DefaultNamespace.Managers;
using DefaultNamespace.Model;
using DefaultNamespace.View;
using UnityEngine;

namespace DefaultNamespace.Controller
{
    public class GameController : EntityController
    {
        #region Inspector Variables
        [SerializeField] private TestProbeController testProbeController;
        [SerializeField] private NotepadAndReadingController notepadAndReadingController;
        [SerializeField] private AudioManager audioManager;
        #endregion

        #region Public Properties
        public TestProbeController TestProbeController => testProbeController;
        public NotepadAndReadingController NotepadAndReadingController => notepadAndReadingController;
        #endregion

        #region Monobehaviour Methods
        private void Start()
        {
            OnGameStart();
        }
        #endregion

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

        public override void OnGameOver()
        {

        }

        public void OnProbeConnectionChanged(WireType redWire, WireType blackWire)
        {
            notepadAndReadingController.OnProbeConnectionChanged(redWire, blackWire);
            GetView<GameView>().OnProbeConnectionChanged(redWire, blackWire);
        }
        #endregion
    }
}