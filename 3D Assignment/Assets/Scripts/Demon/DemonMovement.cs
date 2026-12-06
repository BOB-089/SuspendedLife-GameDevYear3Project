using UnityEngine;
using UnityEngine.AI;

public class DemonMovement : MonoBehaviour
{
    private NavMeshAgent agent;
    private Transform player;
    private float baseSpeed;
    [SerializeField] private float maxRepathDelay = 0.5f;
    [SerializeField] private float minRepathDelay = 0f;
    private float repathTimer = 0f;
    [SerializeField] private Transform eyePosition;
    [SerializeField] private Transform[] sightTargets;
    [SerializeField] private float loseSightDelay = 0.2f;
    private float loseSightTimer;
    private bool hasLineOfSight;
    [SerializeField] private float searchRadius = 3f;
    [SerializeField] private float searchTime = 10f;
    private float searchTimer;
    private Vector3 lastKnownPlayerPosition;
    [SerializeField, Range(0f, 1f)] private float hidingEvadeChance = 0.8f;

    [SerializeField] private float speedIncreaseAmount = 0.1f;
    [SerializeField] private float speedIncreaseInterval = 10f;
    private float speedIncreaseTimer;

    private DemonState demonState = DemonState.ChasingPlayer;
    private enum DemonState { ChasingPlayer, FollowingPath, SearchingForPlayer, Recovering }
    private DemonManager demonManager;

    private void Awake()
    {
        demonManager = GetComponent<DemonManager>();
        player = PlayerManager.Instance.transform;
        agent = GetComponent<NavMeshAgent>();
        baseSpeed = agent.speed;
        speedIncreaseTimer = speedIncreaseInterval;
    }

    public void ApplySpeedMultiplier(float speedMultiplier)
    {
        agent.speed = baseSpeed * speedMultiplier;
    }

    private void Update()
    {
        hasLineOfSight = HasLineOfSight();
        agent.updateRotation = !hasLineOfSight;
        if (hasLineOfSight) { FacePlayer(); }

        switch (demonState)
        {
            case DemonState.ChasingPlayer: ChasePlayer(); break;
            case DemonState.FollowingPath: FollowPath(); break;
            case DemonState.SearchingForPlayer: SearchForPlayer(); break;
            case DemonState.Recovering: break;
        }

        UpdateSpeed();
    }

    private void ChasePlayer()
    {
        if (!hasLineOfSight) { demonState = DemonState.FollowingPath; return; }

        loseSightTimer = loseSightDelay;
        lastKnownPlayerPosition = player.position;

        repathTimer -= Time.deltaTime;
        if (repathTimer <= 0f || (!agent.pathPending && agent.remainingDistance < 1f))
        {
            agent.SetDestination(player.position);
            repathTimer = Random.Range(minRepathDelay, maxRepathDelay);
        }
    }

    private void FollowPath()
    {
        if (hasLineOfSight) { demonState = DemonState.ChasingPlayer; return; }

        loseSightTimer -= Time.deltaTime;
        if (loseSightTimer > 0f) { lastKnownPlayerPosition = player.position; }

        agent.SetDestination(lastKnownPlayerPosition);
        if (!agent.pathPending && agent.remainingDistance < 1f) 
        {
            searchTimer = searchTime;
            demonState = DemonState.SearchingForPlayer; 
        }
    }

    private void SearchForPlayer()
    {
        if (hasLineOfSight) { demonState = DemonState.ChasingPlayer; return; }

        searchTimer -= Time.deltaTime;
        if (searchTimer <= 0f)
        {
            demonState = DemonState.ChasingPlayer;
            demonManager.Despawn();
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
        if (PlayerManager.Instance.PlayerHiding.hiding && demonState != DemonState.ChasingPlayer)
        {
            if (Random.value < hidingEvadeChance) { return false; }
        }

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

    private void FacePlayer()
    {
        Vector3 playerDirection = player.position - transform.position;
        playerDirection.y = 0f;
        transform.rotation = Quaternion.LookRotation(playerDirection);
    }

    private void UpdateSpeed()
    {
        speedIncreaseTimer -= Time.deltaTime;
        if (speedIncreaseTimer <= 0f)
        {
            baseSpeed += speedIncreaseAmount;
            agent.speed += speedIncreaseAmount;
            speedIncreaseTimer = speedIncreaseInterval;
        }
    }
}
