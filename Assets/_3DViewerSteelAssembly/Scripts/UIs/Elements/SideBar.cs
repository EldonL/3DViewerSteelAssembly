using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ThreeDViewerSteelAssembly.UIs.Buttons;


namespace ThreeDViewerSteelAssembly.UIs.Elements
{
    public abstract class SideBar : MonoBehaviour
    {
        [SerializeField] private Transform _container;
        [SerializeField] private SquareButton _squareButtonPrefab;
        [SerializeField] protected ButtonListSO ButtonSOList;
        [SerializeField] private bool _isAllowEnableDisableButton;//should be true for tools rail, MoveRotate bar. false for top right (e.g reset) and rotate (bottom center) because those can be clicked multiple times
        protected List<SquareButton> SquareButtonPrefabs = new List<SquareButton>(); 



        protected virtual void Start()
        {
            Init();
        }
        protected virtual void Init()
        {
            foreach (var b in ButtonSOList.ButtonSOs)
            {
                var result = Instantiate(_squareButtonPrefab, _container);
                result.Init(b.ButtonId, b.ButtonName, b.ButtonSprite, b.OnButtonClickAction, b.IsInteractable,b.IsActiveOnStart, HandleSquareButtonClicked, b.SubMenu);
                SquareButtonPrefabs.Add(result);
            }
        }

        internal void IsEnableContainer(bool isEnable)
        {
            _container.gameObject.SetActive(isEnable);
        }

        private void HandleSquareButtonClicked(SquareButton clickedButton)
        {
            EnableDisableButton(clickedButton);
            OnSquareButtonClicked(clickedButton);
        }

        protected virtual void OnSquareButtonClicked(SquareButton clickedButton)
        {
        }

        private void EnableDisableButton(SquareButton clickedButton)
        {
            if(!_isAllowEnableDisableButton)
            {
                return;
            }
            foreach (var squareButton in  SquareButtonPrefabs)
            {
                if(squareButton.CanInteract)
                {
                    if (squareButton == clickedButton)
                    {
                        squareButton.SetInteractable(false);
                    }
                    else
                    {
                        squareButton.SetInteractable(true);
                    }
                }
            }
        }
    }

}