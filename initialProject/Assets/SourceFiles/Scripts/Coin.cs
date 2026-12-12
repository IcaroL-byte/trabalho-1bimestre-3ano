using UnityEngine;

public class Coin : MonoBehaviour
{
    [Header("Configuração da moeda")]
    [SerializeField] private int hitsToCollect = 5;   // pequena = 5, grande = 10
    [SerializeField] private int coinValue = 1;       // pequena = 1, grande = 3
   // [SerializeField] private GameObject collectEffect;

    private int _currentHits;

    public void TakeHit(int playerID)
    {
        _currentHits++;

        if (_currentHits >= hitsToCollect)
        {
            PlayerOM.CollectCoin(playerID, coinValue);

            /*if (collectEffect != null)
                Instantiate(collectEffect, transform.position, transform.rotation);
            */
            Destroy(gameObject);
        }
    }
}