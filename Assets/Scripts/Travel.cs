using UnityEngine;
using UnityEngine.SceneManagement;

public class Travel : MonoBehaviour
{
    [SerializeField] private Transform destination;
    [SerializeField] private GameObject areaToActivate;
    [SerializeField] private bool requiresAllBossesDefeated = false;
    [SerializeField] private GameManager gameManager;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;
        
        if (requiresAllBossesDefeated && !gameManager.HasDefeatedAllBosses)
        {
            return;
        }

        if (areaToActivate != null)
            areaToActivate.SetActive(true);
            
        other.transform.position = destination.position;
    }
}