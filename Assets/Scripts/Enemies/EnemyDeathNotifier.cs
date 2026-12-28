using UnityEngine;

public class EnemyDeathNotifier : MonoBehaviour
{
    private EnemySpawnGate gate;
    private bool notified;

    public void Init(EnemySpawnGate ownerGate)
    {
        gate = ownerGate;
    }

    private void OnDestroy()
    {
        if (notified || gate == null)
        {
            return;
        }

        notified = true;
        gate.NotifyEnemyDestroyed();
    }
}