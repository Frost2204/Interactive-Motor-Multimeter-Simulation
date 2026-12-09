using System.Collections.Generic;
using Common;
using DefaultNamespace.Managers;
using DefaultNamespace.Model;
using DefaultNamespace.View;

namespace DefaultNamespace.Controller
{
    public class NotepadAndReadingController : EntityController
    {
        #region Private Variables
        private readonly HashSet<string> spawnedEntries = new();
        #endregion

        #region Private Methods
        private bool IsValidCombination(WireType red, WireType black, out int resistance)
        {
            resistance = 0;

            if (red == WireType.Wire_A && black == WireType.Wire_B)
            {
                resistance = 300;
                return true;
            }

            if (red == WireType.Wire_A && black == WireType.Wire_C)
            {
                resistance = 400;
                return true;
            }

            return false;
        }

        private string GetEntryKey(WireType red, WireType black, int resistance)
        {
            return $"{red}+{black}={resistance}";
        }
        #endregion

        #region Public Methods
        public override void OnGameStart()
        {
            view.SetController(this);
            view.OnGameStart();
        }

        public override void OnGameOver()
        {

        }

        public void OnProbeConnectionChanged(WireType redWire, WireType blackWire)
        {
            if (IsValidCombination(redWire, blackWire, out int resistance))
            {
                string displayText = $"{redWire} + {blackWire} - {resistance} Ω";
                GameManager.Instance.UpdateCurrentOhmValue(resistance);
                GetView<NotepadAndReadingView>().UpdateMultimeterReading($"0{resistance}");

                string entryKey = GetEntryKey(redWire, blackWire, resistance);

                if (!spawnedEntries.Contains(entryKey))
                {
                    spawnedEntries.Add(entryKey);

                    GetView<NotepadAndReadingView>().ShowNotepad();
                    GetView<NotepadAndReadingView>().AddNotepadEntry(displayText);

                    AudioManager.Instance.PlayBeep();
                }
            }
            else
            {
                GetView<NotepadAndReadingView>().UpdateMultimeterReading("0000");
            }
        }
        #endregion
    }
}