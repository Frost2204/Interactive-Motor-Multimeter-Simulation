using System;
using Common;
using DefaultNamespace.Model;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace DefaultNamespace.View
{
    public class GameView : EntityView
    {
        #region Enums
        #endregion Enums

        #region Inspector Variables
        [SerializeField] private Button failButton;
        [SerializeField] private Button passButton;
        [SerializeField] private Button submitButton;

        [Header("Result Panel")]
        [SerializeField] private Button[] retryButton;
        [SerializeField] private GameObject resultPanel;
        [SerializeField] private TextMeshProUGUI resultText;

        #endregion Inspector Variables

        #region Public Variables
        #endregion Public Variables

        #region Private Variables
        private ResultSelection currentSelection = ResultSelection.NULL;
        #endregion Private Variables

        #region Private Methods
        private void ButtonInit()
        {
            failButton.onClick.RemoveAllListeners();
            passButton.onClick.RemoveAllListeners();
            submitButton.onClick.RemoveAllListeners();
            retryButton[0].onClick.RemoveAllListeners();
            retryButton[1].onClick.RemoveAllListeners();

            failButton.onClick.AddListener(OnFailButtonClick);
            passButton.onClick.AddListener(OnPassButtonClick);
            submitButton.onClick.AddListener(OnSubmitButtonClick);
            retryButton[0].onClick.AddListener(OnRetryButtonClick);
            retryButton[1].onClick.AddListener(OnRetryButtonClick);
        }

        private void OnRetryButtonClick()
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        private void OnFailButtonClick()
        {
            if (currentSelection == ResultSelection.FAIL)
            {
                SetSelection(ResultSelection.NULL);
            }
            else
            {
                SetSelection(ResultSelection.FAIL);
            }
        }

        private void OnPassButtonClick()
        {
            if (currentSelection == ResultSelection.PASS)
            {
                SetSelection(ResultSelection.NULL);
            }
            else
            {
                SetSelection(ResultSelection.PASS);
            }
        }

        private void OnSubmitButtonClick()
        {
            if (currentSelection == ResultSelection.NULL)
            {
                return;
            }

            resultPanel.gameObject.SetActive(true);

            if (GameManager.Instance.CurrentOhmValue == 400)
            {
                resultText.text = "Good Job!";
            }
            else
            {
                resultText.text = "Not Correct!";
            }
        }

        private void SetSelection(ResultSelection selection)
        {
            currentSelection = selection;
            submitButton.gameObject.SetActive(currentSelection != ResultSelection.NULL);

            AnimateButton(passButton, currentSelection == ResultSelection.PASS);
            AnimateButton(failButton, currentSelection == ResultSelection.FAIL);
        }

        private void AnimateButton(Button button, bool isSelected)
        {
            float targetScale = isSelected ? 1.2f : 1f;

            button.transform.DOKill();
            button.transform.DOScale(targetScale, 0.4f);
        }

        #endregion Private Methods

        #region Public Methods
        public override void OnGameStart()
        {
            failButton.gameObject.SetActive(false);
            passButton.gameObject.SetActive(false);
            submitButton.gameObject.SetActive(false);
            resultPanel.gameObject.SetActive(false);

            currentSelection = ResultSelection.NULL;

            ButtonInit();
        }

        public override void OnGameOver()
        {

        }

        public void OnProbeConnectionChanged(WireType redWire, WireType blackWire)
        {
            if (redWire != WireType.NULL && blackWire != WireType.NULL)
            {
                failButton.gameObject.SetActive(true);
                passButton.gameObject.SetActive(true);
            }
            else
            {
                failButton.gameObject.SetActive(false);
                passButton.gameObject.SetActive(false);
                SetSelection(ResultSelection.NULL);
            }
        }
        #endregion Public Methods
    }
}