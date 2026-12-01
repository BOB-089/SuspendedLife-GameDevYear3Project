using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class DemonMovement : MonoBehaviour
{
    private NavMeshAgent agent;
    private Transform player;
    [SerializeField, Range(0f, 1f)] private float minSpeedMultiplier = 0.25f;
    private float baseSpeed;
    [SerializeField] private float maxRepathDelay = 0.5f;
    [SerializeField] private float minRepathDelay = 0f;
    private float repathTimer = 0f;
    [SerializeField] private Transform eyePosition;
    [SerializeField] private Transform[] sightTargets;
    [SerializeField] private float loseSightDelay = 0.2f;
    private float loseSightTimer;
    [SerializeField] private float searchRadius = 3f;
    [SerializeField] private float searchTime = 10f;
    private float searchTimer;
    private Vector3 lastKnownPlayerPosition;

    private DemonState demonState = DemonState.ChasingPlayer;
    private enum DemonState { ChasingPlayer, FollowingPath, SearchingForPlayer, Recovering }

    private void Awake()
    {
        player = PlayerManager.Instance.transform;
        agent = GetComponent<NavMeshAgent>();
        baseSpeed = agent.speed;
    }

    public void ApplySpeedReduction(float currentSpeedReduction)
    {
        agent.speed = Mathf.Max(baseSpeed * minSpeedMultiplier, baseSpeed - currentSpeedReduction);
    }

    private void Update()
    {
        switch (demonState)
        {
            case DemonState.ChasingPlayer: ChasePlayer(); break;
            case DemonState.FollowingPath: FollowPath(); break;
            case DemonState.SearchingForPlayer: SearchForPlayer(); break;
            case DemonState.Recovering: break;
        }
    }

    private void ChasePlayer()
    {
        if (PlayerManager.Instance.PlayerHiding.hiding)
        {
            if (HasLineOfSight())
            {
                loseSightTimer = loseSightDelay;
            }
            else
            {
                loseSightTimer -= Time.deltaTime;
                if (loseSightTimer <= 0f) { demonState = DemonState.FollowingPath; return; }
            }
        }
        repathTimer -= Time.deltaTime;
        if (repathTimer <= 0f || (!agent.pathPending && agent.remainingDistance < 1f))
        {
            agent.SetDestination(player.position);
            repathTimer = Random.Range(minRepathDelay, maxRepathDelay);
        }
        lastKnownPlayerPosition = player.position;
    }

    private void FollowPath()
    {
        if (HasLineOfSight()) { demonState = DemonState.ChasingPlayer; return; }
        if (!agent.pathPending && agent.remainingDistance < 1f) 
        {
            searchTimer = searchTime;
            demonState = DemonState.SearchingForPlayer; 
        }
        agent.SetDestination(lastKnownPlayerPosition);
    }

    private void SearchForPlayer()
    {
        Debug.Log("Searching");
        if (HasLineOfSight()) { demonState = DemonState.ChasingPlayer; return; }
        searchTimer -= Time.deltaTime;
        if (searchTimer <= 0f)
        {
            demonState = DemonState.ChasingPlayer;
            gameObject.SetActive(false); // TODO add effects and sounds
            return;
        }

        if (!agent.pathPending && agent.remainingDistance < 1f)
        {
            Vector2 searchOffset = Random.insideUnitCircle * searchRadius;
            Vector3 searchPoint = lastKnownPlayerPosition + new Vector3(searchOffset.x, 0f, searchOffset.y);
            if (NavMesh.SamplePosition(searchPoint, out NavMeshHit hit, 1f, NavMesh.AllAreas)) { agent.SetDestination(hit.position); }
        }
    }

    private bool HasLineOfSight()
    {
        foreach (Transform target in sightTargets)
        {
            Vector3 direction = target.position - eyePosition.position;
            if (Physics.Raycast(eyePosition.position, direction.normalized, out RaycastHit hit,  direction.magnitude, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            {
                if (hit.transform == player) { Debug.DrawRay(eyePosition.position, direction, Color.green); return true; }
                Debug.DrawRay(eyePosition.position, direction, Color.red);
            }
        }
        return false;
    }
}