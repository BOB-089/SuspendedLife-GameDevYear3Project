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

    private void Awake()
    {
        player = PlayerManager.Instance.transform;
        agent = GetComponent<NavMeshAgent>();
        baseSpeed = agent.speed;
    }

    private void Update()
    {
        agent.SetDestination(player.position); // TODO: Improve pathing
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