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

        internal void Init(int buttonId,string buttonName, Sprite buttonImage, SendReceiveEventSO onButtonClickAction, bool isInteractable,bool isActiveOnStart, Action<SquareButton> onClicked, SideBar subMenuPrefab)
        {
            _buttonId = buttonId;
            _buttonName.text = buttonName;
            _buttonImage.sprite = buttonImage;
            _onButtonClickAction = onButtonClickAction;
            _onClicked = onClicked;
            _subMenuPrefab = subMenuPrefab;
            _buttonElement.onClick.AddListener(OnButtonClicked);
            gameObject.SetActive(isActiveOnStart);


            SetInteractable(isInteractable);
            _canInteract = isInteractable;
        }

        private void OnDestroy()
        {
            _buttonElement.onClick.RemoveAllListeners();
        }
        private void OnButtonClicked()
        {
            _onClicked?.Invoke(this);
            _onButtonClickAction?.RaiseEvent();

            if (_subMenuPrefab == null)
            {
                return;
            }
            if (_subMenuInstance ==null)
            {
                _subMenuInstance = Instantiate(_subMenuPrefab, transform);
            }
            _subMenuInstance.IsEnableContainer(true);
            
        }

        internal void SetInteractable(bool isInteractable)
        {
            _buttonElement.interactable = isInteractable;
        }

        internal void SetImage(Sprite sprite)
        {
            _buttonImage.sprite = sprite; 
        }
        
    }

}