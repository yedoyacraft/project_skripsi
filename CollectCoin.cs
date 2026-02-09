using UnityEngine;

public class CollectCoin : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player")) // pastikan player punya tag "Player"
        {
            // Koin hilang
            gameObject.SetActive(false);
        }
    }
}
