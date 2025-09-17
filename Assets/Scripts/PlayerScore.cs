using UnityEngine;

public class PlayerScore : MonoBehaviour
{
    private int _playerScore = 0;
    private int _targetScore = 0;

    public bool GoalReached => _playerScore >= _targetScore;

    private void Start()
    {
        Coin[] coins = GameObject.FindObjectsByType<Coin>(FindObjectsSortMode.None);
        for (int i = 0; i < coins.Length; i++)
        {
            _targetScore += coins[i].Score;
        }
        

    }
    public void AddScore(int score)
    {
        _playerScore += score;
        Debug.Log("Player Score: " + _playerScore);
        if (_playerScore >= _targetScore)
        {
            Debug.Log("You Win!");
        }
    }
}
