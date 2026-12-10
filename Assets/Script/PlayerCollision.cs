using UnityEngine;

public class PlayerCollision : MonoBehaviour
{
    private GameManager gameManager;
    
    private void Awake()
    {
        gameManager = FindAnyObjectByType<GameManager>();
        
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Coin"))
        {
            AudioManager.Instance?.PlayCoinSound();

            // Chuyển việc xử lý Coin cho GameManager
            if (gameManager != null) gameManager.CollectCoin(collision.gameObject);
        }
        else if ( collision.CompareTag("Trap"))
        {
            gameManager.ProcessPlayerDeath(this.gameObject); 
            
        }
        else if (collision.CompareTag("Enemy"))
        {
            gameManager.ProcessPlayerDeath(this.gameObject);

        }
        else if (collision.CompareTag("Key"))
        {
            Destroy(collision.gameObject);
            gameManager.GameWin();

        }
    }
}
