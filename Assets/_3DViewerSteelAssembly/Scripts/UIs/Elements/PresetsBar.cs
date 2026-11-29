
namespace ThreeDViewerSteelAssembly.UIs.Elements
{
    public class PresetsBar : SideBar
    {
        public void DisableSelectedPresetViewButton(int id)
        {
            foreach (var squareButtonPrefab in SquareButtonPrefabs)
            {
                if (squareButtonPrefab.ButtonId == id)
                {
                    squareButtonPrefab.gameObject.SetActive(false);
                    continue;
                }
                squareButtonPrefab.gameObject.SetActive(true);
            }

        }
        

    }
}