using UnityEngine;
using UnityEngine.Events;
public class ReceiveIntEvents : MonoBehaviour
{
    [SerializeField] private SendReceiveIntEventSO sendReceiveIntEventSO;

    [SerializeField] private bool _isRequireValue = true;
    [SerializeField] private int requiredValue;    
    [SerializeField] private UnityEvent<int> response;


    private void OnEnable()
    {
        sendReceiveIntEventSO.OnEventRaised += OnEventRaised;
    }

    private void OnDisable()
    {
        sendReceiveIntEventSO.OnEventRaised -= OnEventRaised;
    }

    private void OnEventRaised(int result)
    {
        if (_isRequireValue)
        {
            if (requiredValue == result)
            {
                response?.Invoke(result);
            }
        }
        else
        {
            response?.Invoke(result);
        }
    
    }
}
