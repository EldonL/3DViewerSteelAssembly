using UnityEngine;
using UnityEngine.Events;
using ThreeDViewerSteelAssembly.UIs.Elements;

[CreateAssetMenu(menuName = "Button/ButtonSO", fileName = "ButtonSO")]
public class ButtonSO : ScriptableObject
{
    [SerializeField] private int _buttonId; 
    public int ButtonId { get => _buttonId;  }
    [SerializeField] private string _buttonName;
    public string ButtonName { get => _buttonName; }
    [SerializeField] private Sprite _buttonSprite; 
    public Sprite ButtonSprite { get => _buttonSprite; }

    [SerializeField] private SendReceiveEventSO _onButtonClickAction;
    public SendReceiveEventSO OnButtonClickAction => _onButtonClickAction;

    [SerializeField] private bool _isInteractable;
    public bool IsInteractable { get => _isInteractable; }
    [SerializeField] private bool _isActiveOnStart = true;
    public bool IsActiveOnStart { get => _isActiveOnStart; }

    [SerializeField] private SideBar _subMenu;
    public SideBar SubMenu { get => _subMenu; }

}
