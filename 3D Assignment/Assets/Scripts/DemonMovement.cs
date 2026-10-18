using UnityEngine;
using UnityEngine.AI;

public class DemonMovement : MonoBehaviour
{
    private NavMeshAgent agent;
    private Transform player;

    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
        player = PlayerManager.Instance.transform;
    }

    private void Update()
    {
        Debug.Log("Updating demon destination");
        agent.SetDestination(player.position);
    }
}