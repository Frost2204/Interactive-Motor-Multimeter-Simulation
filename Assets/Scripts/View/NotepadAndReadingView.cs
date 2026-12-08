using System;
using Common;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace DefaultNamespace.View
{
    public class NotepadAndReadingView : EntityView
    {
        #region Inspector Variables
        [SerializeField] private TextMeshProUGUI multimeterReading;

        [Header("Notepad Section")]
        [SerializeField] private GameObject notepadGameObject;
        [SerializeField] private notepadComponent notepadComponentPrefab;
        #endregion Inspector Variables

        #region Public Variables
        #endregion Public Variables

        #region Private Variables
        #endregion Private Variables

        #region Private Methods
        #endregion Private Methods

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
            multimeterReading.text = text;
        }
        #endregion Public Methods
    }
}
