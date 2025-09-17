using UnityEngine;

public class Door : MonoBehaviour
{
    [SerializeField]
    private float _timeToOpen = 2.0f;
    [SerializeField]
    private float _OpeningSpeed = 4.0f;


    private float _openTimeRemaining = 0.0f;


    
    public void Open()
    {
        _openTimeRemaining = _timeToOpen;

    }

    private void Update()
    {
        if (_openTimeRemaining > 0.0f)
        {
            _openTimeRemaining -= Time.deltaTime;
            transform.Translate(Vector3.up * _OpeningSpeed * Time.deltaTime);
           
        }
    }





}
