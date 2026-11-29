

using System.Linq;
using UnityEngine;

namespace ThreeDViewerSteelAssembly.UIs.Elements
{
    public class HeaderRightBar : SideBar
    {
        [SerializeField] private ButtonListSO _presetBarList;
        [SerializeField] private ButtonSO _presetButtonToChangeSprite; 

        public void SetSpriteToPresetButton(int id)
        {
            var buttonToChangeSprite = SquareButtonPrefabs.FirstOrDefault(b => b.ButtonId == _presetButtonToChangeSprite.ButtonId);
            var presetButtonSelected = _presetBarList.ButtonSOs.FirstOrDefault(p => p.ButtonId == id);
            buttonToChangeSprite.SetImage(presetButtonSelected.ButtonSprite);                

        }
    }
}