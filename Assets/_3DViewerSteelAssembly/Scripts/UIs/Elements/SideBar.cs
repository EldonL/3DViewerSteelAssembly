using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ThreeDViewerSteelAssembly.UIs.Buttons;


namespace ThreeDViewerSteelAssembly.UIs.Elements
{
    public abstract class SideBar : MonoBehaviour
    {

        [SerializeField] private Transform container;
        [SerializeField] private SquareButton _squareButtonPrefab;
        [SerializeField] private ButtonListSO buttonListSO;
        [SerializeField] private bool _isAllowEnableDisableButton;//should be true for tools rail, MoveRotate bar. false for top right (e.g reset) and rotate (bottom center) because those can be clicked multiple times
        protected List<SquareButton> SquareButtonPrefabs = new List<SquareButton>(); 



        protected virtual void Start()
        {
            Init();
        }
        internal void Init()
        {
            foreach (var b in buttonListSO.ButtonSOs)
            {
                var result = Instantiate(_squareButtonPrefab, container);
                result.Init(b.ButtonId,b.ButtonName, b.ButtonSprite, b.OnButtonClickAction, b.IsInteractable, EnableDisableButton, b.SubMenu);
                SquareButtonPrefabs.Add(result);
            }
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