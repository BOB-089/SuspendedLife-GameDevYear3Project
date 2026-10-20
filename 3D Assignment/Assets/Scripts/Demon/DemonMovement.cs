using System.Collections;
using UnityEngine;
using UnityEngine.AI;

public class DemonMovement : MonoBehaviour
{
    [SerializeField, Range(0f, 1f)] private float slowPercentPerDamage = 0.05f;
    [SerializeField] private float damageSlowDuration = 1f;
    private float baseSpeed;
    private float slowMultiplier = 1f;
    private NavMeshAgent agent;
    private Transform player;
    private Coroutine slowCoroutine;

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

    public void ApplySlow(float damage) // currently resets the highest slow even if applying a weaker one - TODO improve logic
    {
        if (slowCoroutine != null) { StopCoroutine(slowCoroutine); }
        float newSlowMultiplier = Mathf.Clamp(1f - (damage * slowPercentPerDamage), 0.25f, 1f);
        slowMultiplier = Mathf.Min(slowMultiplier, newSlowMultiplier);
        slowCoroutine = StartCoroutine(ApplySlowCoroutine());
    }

    private IEnumerator ApplySlowCoroutine()
    {
        agent.speed = baseSpeed * slowMultiplier;
        yield return new WaitForSeconds(damageSlowDuration);
        agent.speed = baseSpeed;
        slowMultiplier = 1f;
    }
}