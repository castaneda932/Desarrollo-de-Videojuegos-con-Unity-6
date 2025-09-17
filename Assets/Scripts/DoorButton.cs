using UnityEngine;
using UnityEngine.Events;

public class DoorButton : MonoBehaviour
{
    [SerializeField]
    private UnityEvent _event = null;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            if (_event != null)
            {
                _event.Invoke();
            }
        }
    }

}
