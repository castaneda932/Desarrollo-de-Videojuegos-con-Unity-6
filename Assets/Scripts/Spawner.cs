using UnityEngine;

public class Spawner : MonoBehaviour
{

    [SerializeField]
    private int _spawnCount = 5;
    [SerializeField]
    private float _distance = 1.0f;
    [SerializeField]
    private GameObject _coinPrefab = null;

    private void Awake()
    {
        for (int i = 0; i < _spawnCount; i++)
        {
            Vector3 position = transform.position;
            position.x += Random.Range(-_distance, _distance);
            position.z += Random.Range(-_distance, _distance);
            Instantiate(_coinPrefab, position, Quaternion.identity);
        }
      
    }
}
