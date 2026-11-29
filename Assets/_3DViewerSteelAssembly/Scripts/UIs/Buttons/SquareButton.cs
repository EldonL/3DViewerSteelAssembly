using System;
using ThreeDViewerSteelAssembly.UIs.Elements;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ThreeDViewerSteelAssembly.UIs.Buttons
{
    public class SquareButton : MonoBehaviour
    {
        private int _buttonId; 
        public int ButtonId{ get => _buttonId; }
        [SerializeField] private TextMeshProUGUI _buttonName;
        [SerializeField] private Image _buttonImage;
        [SerializeField] private Button _buttonElement;
        private bool _canInteract; //only usign this because the requriement said that "Outside the tool rail, only the controls that this document names must work. Show the others disabled". This will help with sidebar
        public bool CanInteract { get => _canInteract; }
        private SendReceiveEventSO _onButtonClickAction;
        private Action<SquareButton> _onClicked;
        private SideBar _subMenuPrefab;
        private SideBar _subMenuInstance;

        [SerializeField] private SendReceiveIntEventSO _onSetPresetButtonId;
        internal void Init(int buttonId,string buttonName, Sprite buttonImage, SendReceiveEventSO onButtonClickAction, bool isInteractable, Action<SquareButton> onClicked, SideBar subMenuPrefab)
        {
            _buttonId = buttonId;
            _buttonName.text = buttonName;
            _buttonImage.sprite = buttonImage;
            _onButtonClickAction = onButtonClickAction;
            _onClicked = onClicked;
            _subMenuPrefab = subMenuPrefab;
            _buttonElement.onClick.AddListener(OnButtonClicked);


            SetInteractable(isInteractable);
            _canInteract = isInteractable;
        }

        private void OnButtonClicked()
        {
            _onClicked?.Invoke(this);
            _onButtonClickAction?.RaiseEvent();
            _onSetPresetButtonId.RaiseEvent(ButtonId);

            if (_subMenuPrefab == null)
            {
                return;
            }
            if (_subMenuPrefab != null)
            {
                _subMenuInstance = Instantiate(_subMenuPrefab, transform);
            }
            _subMenuInstance.gameObject.SetActive(true);
            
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