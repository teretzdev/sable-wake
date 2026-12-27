using UnityEngine;
using UnityEngine.SceneManagement;
using LLMController.Junkyard;

/// <summary>
/// Place on a trigger collider in the Garage (warehouse_garages) scene.
/// When the player enters, advances the chain: Garage -> Arena.
/// </summary>
public class GarageArenaTrigger : MonoBehaviour
{
    [SerializeField] private string arenaScene = "arena_a";

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            JunkyardSceneChain.Instance?.AdvanceToArena();
        }
    }
}