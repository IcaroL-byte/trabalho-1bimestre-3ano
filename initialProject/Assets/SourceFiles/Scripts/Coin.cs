using System;
using UnityEngine;


public class Coin : MonoBehaviour
{
    [Header("Configuração da moeda")]
    [SerializeField] private int hitsToCollect = 5;   // pequena = 5, grande = 10
    [SerializeField] private int coinValue = 1;       // pequena = 1, grande = 3
    

    private int _currentHits;
    private string _id;

    // Valor em pontos desta moeda (usado pelo LevelManager para somar o total da fase)
    public int Value => coinValue;

    // ID único baseado na cena + posição (usado para lembrar quais moedas já foram coletadas)
    public string ID
    {
        get
        {
            if (_id == null)
            {
                Vector3 p = transform.position;
                _id = FormattableString.Invariant($"{gameObject.scene.name}|{p.x:F2}|{p.y:F2}|{p.z:F2}");
            }
            return _id;
        }
    }

    public void TakeHit(int playerID)
    {
        _currentHits++;
        if (_currentHits < hitsToCollect) return;

        PlayerOM.CollectCoin(playerID, coinValue);
        PlayerOM.RemoveCoin(ID);

       

        Destroy(gameObject);
    }
}