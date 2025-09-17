using StarterAssets;
using System;
using Unity.Mathematics;
using UnityEngine;

public class GameTimeCounter : MonoBehaviour
{
    private const float KCountDownTime = 3.0f;
    private float _countDownTimerRemainig = KCountDownTime;
    private float _lastCountDownTimerRemainig = KCountDownTime;
    private float _gameTime = 0.0f;

    private PlayerScore _playerScore = null;
    private FirstPersonController _fpsController = null;

    private bool _isPlaying = false;
    private bool _gameFinished = false;

    private void Start()
    {
        _playerScore = GetComponent<PlayerScore>();
        _fpsController = GetComponent<FirstPersonController>();
        _fpsController.enabled = false;

    }

    private void Update()
    {
        if (!_isPlaying)
        {
            _countDownTimerRemainig = MathF.Max(_countDownTimerRemainig - Time.deltaTime, 0.0f);
            int countDownInt = Mathf.FloorToInt(_countDownTimerRemainig);
            int lastCountDownInt = Mathf.FloorToInt(_lastCountDownTimerRemainig);
            if(countDownInt < lastCountDownInt)
            {
                Debug.Log(lastCountDownInt);
            }
            _lastCountDownTimerRemainig = _countDownTimerRemainig;
            if (_countDownTimerRemainig <= 0.0f)
            {
                Debug.Log("GO!");
                _isPlaying = true;
                _fpsController.enabled = true;
            }
        }
        else
        {
            if ( !_gameFinished)
            {
                _gameTime += Time.deltaTime;
                if (_playerScore.GoalReached)
                {

                    Debug.Log("Game Time: " + _gameTime);
                    _gameFinished = true;
                }
            }
            
        }

    }
}
