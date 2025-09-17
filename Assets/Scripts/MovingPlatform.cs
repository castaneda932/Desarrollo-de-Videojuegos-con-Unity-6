using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    [SerializeField]
    private Transform _WayPoint1 = null;
    [SerializeField]
    private Transform _WayPoint2 = null;
    [SerializeField]
    private float _Speed = 3.0f;
    [SerializeField]
    private float distanceToStop = 0.8f;


    private Transform _currentWaypoints = null;

    private void Start()
    {
        transform.position = _WayPoint1.position;
        _currentWaypoints = _WayPoint2;
    }

    private void Update()
    {
        // Mover la plataforma hacia el waypoint actual
        transform.position = Vector3.MoveTowards(transform.position, _currentWaypoints.position, _Speed * Time.deltaTime);

        // Si está cerca del waypoint, cambiar al otro
        if (Vector3.Distance(transform.position, _currentWaypoints.position) < distanceToStop)
        {
            _currentWaypoints = _currentWaypoints == _WayPoint1 ? _WayPoint2 : _WayPoint1;
        }
    }

}
