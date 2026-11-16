using UnityEngine;

public class DynamicObstacle : MonoBehaviour
{
    [SerializeField] private bool canToggle;
    [SerializeField] private GameObject impactCollider;
    [SerializeField] private float impactDamage = 0f;
    [SerializeField] private float transitionSpeed = 1f;
    private bool triggered = false;
    private float targetState;

    private Animator animator;
    private bool IsMoving()
    {
        if (canToggle) { return Mathf.Abs(animator.GetFloat("State") - targetState) > 0.01f; }
        return animator.speed > 0f;
    }

    private void Awake()
    {
        animator = GetComponent<Animator>();
        ChildTriggerListener listener = impactCollider.AddComponent<ChildTriggerListener>();
        listener.obstacle = this;
    }

    private void Update()
    {
        if (canToggle)
        {
            float currentState = animator.GetFloat("State");
            animator.SetFloat("State", Mathf.MoveTowards(currentState, targetState, transitionSpeed * Time.deltaTime));
        }
    }

    public void Trigger()
    {
        if (canToggle) { ToggleState(); return; }
        if (triggered) return;
        triggered = true;
        animator.speed = transitionSpeed;
        animator.SetTrigger("Trigger");
    }

    private void ToggleState()
    {
        triggered = !triggered;
        targetState = triggered ? 1f : 0f;
    }

    public void HandleImpact(Collider other)
    {
        if (other.isTrigger || other.transform.IsChildOf(transform)) { return; }

        if (other.CompareTag("Player"))
        {
            Debug.Log("hit player"); // TODO: Damage player and push aside
        }
        else if (other.CompareTag("Demon"))
        {
            Debug.Log("hit demon"); // TODO: Damage demon and push aside
        }
        else 
        { 
            if (canToggle) { targetState = animator.GetFloat("State"); }
            else { animator.speed = 0f; }
        }
    }

    private class ChildTriggerListener : MonoBehaviour
    {
        public DynamicObstacle obstacle;

        private void OnTriggerEnter(Collider other)
        {
            if (obstacle.IsMoving()) { obstacle.HandleImpact(other); }
        }
    }
}