using UnityEngine;

public class Coin : MonoBehaviour
{

    [SerializeField]
    private int _score =1;

    public int Score => _score;

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            PlayerScore playerScore = other.GetComponent<PlayerScore>();
            if (playerScore != null)
            {
                playerScore.AddScore(_score);
            }
            Destroy(gameObject);
        }


    }
    
}
