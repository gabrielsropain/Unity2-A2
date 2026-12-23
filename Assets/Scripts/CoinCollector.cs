using UnityEngine;
using UnityEngine.Events;

public class CoinCollector : MonoBehaviour
{
    public UnityEvent onCoinCollected;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Coin")) return;
        Destroy(other.gameObject);
        onCoinCollected.Invoke();
    }
}