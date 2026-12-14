
using UnityEngine;

public class VictoryZone : MonoBehaviour
{
    private bool _activated;

    private void Reset()
    {
        GetComponent<Collider>().isTrigger = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (_activated)
            return;

        if (other.GetComponentInParent<Player>() == null)
            return;

        if (LevelManager.Instance == null)
            return;

        _activated = true;
        LevelManager.Instance.CompleteLevel();
    }
}
