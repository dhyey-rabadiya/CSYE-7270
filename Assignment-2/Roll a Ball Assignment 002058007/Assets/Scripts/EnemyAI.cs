using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{
    public NavMeshAgent agent;
    public GameObject player; // Drag Player here in Inspector
    
    private PlayerController playerScript; 

    void Start()
    {
        agent = GetComponent<NavMeshAgent>();
        
        if (player != null)
        {
            playerScript = player.GetComponent<PlayerController>();
        }
    }

    void Update()
    {
        if (playerScript == null) return;

        // "SLEEPING" LOGIC:
        // Only chase if the player has collected at least 1 item.
        if (playerScript.count > 0)
        {
            agent.SetDestination(player.transform.position);
        }
    }

    // "KILLER" LOGIC:
    // If the enemy touches the player, Game Over.
    void OnCollisionEnter(Collision other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            // Call the Die() function we wrote in the Player script
            playerScript.Die();
        }
    }
}