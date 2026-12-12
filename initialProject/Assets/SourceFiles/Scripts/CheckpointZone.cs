using UnityEngine;

public class CheckpointZone : MonoBehaviour
{
    [Tooltip("Ponto onde o jogador reaparece. Se vazio, usa o centro do collider.")]
    [SerializeField] private Transform spawnPoint;

    private void Reset() { GetComponent<Collider>().isTrigger = true; }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<Player>() == null) return;

        Vector3 pos = spawnPoint != null ? spawnPoint.position : GetComponent<Collider>().bounds.center;
        if (LevelManager.Instance != null) LevelManager.Instance.ActivateCheckpoint(pos);
    }
}