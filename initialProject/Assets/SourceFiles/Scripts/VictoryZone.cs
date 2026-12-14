using UnityEngine;


public class VictoryZone : MonoBehaviour
{
    private void Reset() { GetComponent<Collider>().isTrigger = true; }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log($"[VictoryZone] Algo entrou: {other.name}");

        if (other.GetComponentInParent<Player>() == null) 
        {
            Debug.LogWarning("[VictoryZone] O objeto não tem o script Player!");
            return;
        }

        if (LevelManager.Instance == null) 
        {
            Debug.LogError("[VictoryZone] LevelManager.Instance está nulo na cena!");
            return;
        }

        Debug.Log("[VictoryZone] Chamando CompleteLevel...");
        LevelManager.Instance.CompleteLevel();
    }
}