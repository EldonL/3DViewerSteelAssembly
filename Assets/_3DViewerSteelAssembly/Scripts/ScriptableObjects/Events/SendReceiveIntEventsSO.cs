using UnityEngine;
using UnityEngine.Events;

[CreateAssetMenu(menuName = "Events/SendReceiveIntEvent", fileName = "SendReceiveIntEventSO")]
public class SendReceiveIntEventSO :  ScriptableObject
{
    public UnityAction<int> OnEventRaised;


    public void RaiseEvent(int result)
    {
        if (OnEventRaised != null)
        {
            OnEventRaised.Invoke(result);
        }
    }
}

