using UnityEngine;

public class VanisihingPlatform : MonoBehaviour
{
    [SerializeField]
    private float _timeActive = 1.0f;
    [SerializeField]
    private float _timeInactive = 1.0f;
    [SerializeField]
    private float _initialTimeActive = 1.0f;

    private float _timeRemaining = 0.0f;
    private bool _inactive = false;

    private Renderer _renderer = null;
    private Collider _collider = null;

    private void Start()
    {
        _timeRemaining = _initialTimeActive;
        _renderer = GetComponent<Renderer>();
        _collider = GetComponent<Collider>();
    }

    private void Update()
    {
        _timeRemaining -= Time.deltaTime;
        if (_timeRemaining <= 0.0f)
        {
            _inactive = !_inactive;
            _timeRemaining = _inactive ? _timeInactive : _timeActive;
            // Cambiar la visibilidad y colisión de la plataforma
            GetComponent<Renderer>().enabled = !_inactive;
            GetComponent<Collider>().enabled = !_inactive;
        }

    }


}
