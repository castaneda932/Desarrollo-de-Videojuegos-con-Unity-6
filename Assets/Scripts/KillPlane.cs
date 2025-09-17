using UnityEngine;

public class KillPlane : MonoBehaviour
{
    [SerializeField] 
    private Transform _spawnPoint = null;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            other.transform.position = _spawnPoint.position;
            Physics.SyncTransforms();
        }
    }
}
