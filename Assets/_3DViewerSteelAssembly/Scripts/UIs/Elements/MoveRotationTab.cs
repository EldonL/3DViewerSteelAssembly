
namespace ThreeDViewerSteelAssembly.UIs.Elements
{
    public class MoveRotationTab : SideBar
    {
        public void EnableButtonInteractionsOnThisBarWhenCustomSelected()
        {
            foreach (var squareButton in SquareButtonPrefabs)
            {
                squareButton.SetInteractable(true);
            }

        }
    }

}