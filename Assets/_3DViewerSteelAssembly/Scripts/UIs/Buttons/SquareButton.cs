using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ThreeDViewerSteelAssembly.UIs.Buttons
{
    public class SquareButton : MonoBehaviour
    {
        [SerializeField] private TextMeshProUGUI _buttonName;
        [SerializeField] private Image _buttonImage;
        [SerializeField] private Button _buttonElement;
        private bool _canInteract; //only usign this because the requriement said that "Outside the tool rail, only the controls that this document names must work. Show the others disabled". This will help with sidebar
        public bool CanInteract { get => _canInteract; }
        private SendReceiveEventSO _onButtonClickAction;
        private Action<SquareButton> _onClicked;



        internal void Init(string buttonName, Sprite buttonImage, SendReceiveEventSO onButtonClickAction, bool isInteractable, Action<SquareButton> onClicked)
        {
            _buttonName.text = buttonName;
            _buttonImage.sprite = buttonImage;
            _onButtonClickAction = onButtonClickAction;
            _onClicked = onClicked;
            _buttonElement.onClick.AddListener(OnButtonClicked);
            SetInteractable(isInteractable);
            _canInteract = isInteractable;
        }

        private void OnButtonClicked()
        {
            _onClicked?.Invoke(this);
            _onButtonClickAction.RaiseEvent();
        }

        internal void SetInteractable(bool isInteractable)
        {
            _buttonElement.interactable = isInteractable;
        }

        private void OnDestroy()
        {
            _buttonElement.onClick.RemoveAllListeners();
        }
    }

}