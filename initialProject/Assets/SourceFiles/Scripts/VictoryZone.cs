using UnityEngine;


public class VictoryZone : MonoBehaviour
{
    private void Reset() { GetComponent<Collider>().isTrigger = true; }

    private void OnTriggerEnter(Collider other)
    {
        if (other.GetComponentInParent<Player>() == null) return;
        if (LevelManager.Instance != null) LevelManager.Instance.CompleteLevel();
    }
}