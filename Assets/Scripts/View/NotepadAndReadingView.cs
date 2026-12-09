using Common;
using DG.Tweening;
using TMPro;
using UnityEngine;

namespace DefaultNamespace.View
{
    public class NotepadAndReadingView : EntityView
    {
        #region Inspector Variables
        [SerializeField] private TextMeshProUGUI multimeterReading;
        [SerializeField] private Camera camera;

        [Header("Notepad Section")]
        [SerializeField] private GameObject notepadGameObject;
        [SerializeField] private NotepadComponent notepadComponentPrefab;
        #endregion Inspector Variables

        #region Public Methods
        public override void OnGameStart()
        {
            notepadGameObject.SetActive(false);
        }

        public override void OnGameOver()
        {
            
        }

        public void UpdateMultimeterReading(string text)
        {
            if (multimeterReading != null)
            {
                multimeterReading.text = text;
            }
        }

        public void ShowNotepad()
        {
            if (notepadGameObject != null && !notepadGameObject.activeSelf)
            {
                notepadGameObject.SetActive(true);
                camera.transform.DOMoveX(-2f, 1f).SetEase(Ease.InOutSine);
            }
        }

        public void AddNotepadEntry(string text)
        {
            if (notepadComponentPrefab == null || notepadGameObject == null)
            {
                return;
            }

            notepadGameObject.SetActive(true);

            var entry = Instantiate(notepadComponentPrefab, notepadGameObject.transform);
            entry.SetText(text);
        }
        #endregion Public Methods
    }
}