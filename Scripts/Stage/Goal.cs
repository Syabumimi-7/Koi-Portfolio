using UnityEngine;

public class Goal : MonoBehaviour
{
    [SerializeField] private StageController stageController;

    private void OnTriggerEnter(Collider other)
    {
        // プレイヤーと接触したらゴール判定
        if (other.CompareTag("Player"))
        {
            stageController.OnPlayerCleared();
        }
    }
}
