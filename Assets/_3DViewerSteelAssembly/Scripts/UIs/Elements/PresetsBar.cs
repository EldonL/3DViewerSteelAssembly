
using System.Linq;
using ThreeDViewerSteelAssembly.UIs.Buttons;
using UnityEngine;

namespace ThreeDViewerSteelAssembly.UIs.Elements
{
    public class PresetsBar : SideBar
    {
        [SerializeField] private SendReceiveIntEventSO _onSetPresetButtonId;

        protected override void OnSquareButtonClicked(SquareButton clickedButton)
        {
            _onSetPresetButtonId?.RaiseEvent(clickedButton.ButtonId);
        }

        public void DisableSelectedPresetViewButton(int id)
        {
            foreach (var squareButton in SquareButtonPrefabs)
            {               
                if (squareButton.ButtonId == id)
                {
                    squareButton.gameObject.SetActive(false);
                    continue;
                }
                squareButton.gameObject.SetActive(true);
            }
            IsEnableContainer(false);

        }
        

    }
}