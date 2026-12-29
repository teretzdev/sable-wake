using UnityEngine;
using UnityEngine.SceneManagement;
using LLMController.Junkyard;

/// <summary>
/// Place on a trigger collider in the Garage scene.
/// When the player enters, advances the chain: Garage -> Raids.
/// </summary>
public class GarageArenaTrigger : MonoBehaviour
{
    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            JunkyardSceneChain.Instance?.AdvanceToRaids();
        }
    }
}
