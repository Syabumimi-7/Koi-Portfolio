using UnityEngine;

public class Hazard : MonoBehaviour
{
    [SerializeField] private StageController stageController;

    // Playerと接触したら接触判定
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            stageController.OnPlayerFailed();
        }
    }
}
