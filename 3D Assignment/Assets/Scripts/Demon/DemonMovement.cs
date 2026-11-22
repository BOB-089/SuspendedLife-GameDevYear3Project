using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class DemonMovement : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)] private float slowPercentPerDamage = 0.05f;
    [SerializeField] private float damageSlowDuration = 3f;
    [SerializeField, Range(0f, 1f)] private float minSpeedMultiplier = 0.25f;
    private float currentSpeedReduction;
    private float baseSpeed;
    private NavMeshAgent agent;
    private Transform player;
    private Vector3 lastKnownPlayerPosition;
    [SerializeField] private float searchTime = 10f;
    [SerializeField] private float searchRadius = 3f;
    private float searchTimer;

    private DemonState demonState = DemonState.ChasingPlayer;
    private enum DemonState { ChasingPlayer, FollowingPath, SearchingForPlayer, Recovering }

    private void Awake()
    {
        player = PlayerManager.Instance.transform;
        agent = GetComponent<NavMeshAgent>();
        baseSpeed = agent.speed;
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
        // consider path commitment
        // demon can't see player then follow path + hiding adding chance to reduce visibillity + periodic visibility checks
    }

    private void ChasePlayer()
    {
        if (PlayerManager.Instance.PlayerHiding.hiding) { demonState = DemonState.FollowingPath; return; } // TODO check LOS when player hiding instead
        agent.SetDestination(player.position);
        lastKnownPlayerPosition = player.position;
    }

    private void FollowPath()
    {
        if (!agent.pathPending && agent.remainingDistance < 1f) 
        {
            searchTimer = searchTime;
            demonState = DemonState.SearchingForPlayer; 
        }
        // TODO check LOS aswell with if LOS chase
        agent.SetDestination(lastKnownPlayerPosition);
    }

    private void SearchForPlayer()
    {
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

    public void ApplySlow(float damage)
    {
        float speedReduction = damage * slowPercentPerDamage * baseSpeed;
        currentSpeedReduction += speedReduction;
        agent.speed = Mathf.Max(baseSpeed * minSpeedMultiplier, baseSpeed - currentSpeedReduction);
        StartCoroutine(RemoveSlowAfterDuration(speedReduction));
    }

    private IEnumerator RemoveSlowAfterDuration(float speedReduction)
    {
        yield return new WaitForSeconds(damageSlowDuration);
        currentSpeedReduction -= speedReduction;
        currentSpeedReduction = Mathf.Max(0f, currentSpeedReduction);
        agent.speed = Mathf.Max(baseSpeed * minSpeedMultiplier, baseSpeed - currentSpeedReduction);
    }
}