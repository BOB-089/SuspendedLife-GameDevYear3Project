using UnityEngine;

public class DynamicObstacle : MonoBehaviour
{
    [SerializeField] private bool canToggle;
    [SerializeField] private GameObject impactCollider;
    //[SerializeField] private float impactDamage = 0f;
    [SerializeField] private string stateAnimation;
    [SerializeField] private float transitionSpeed = 1f;
    [SerializeField] private bool triggered = false;
    private float targetState;
    private float currentState;

    private Animator animator;

    private bool IsMoving()
    {
        if (canToggle) { return Mathf.Abs(currentState - targetState) > 0.01f; }
        return animator.speed > 0f;
    }

    private void Awake()
    {
        animator = GetComponent<Animator>();
        ChildTriggerListener listener = impactCollider.AddComponent<ChildTriggerListener>();
        listener.obstacle = this;

        if (canToggle)
        {
            if (string.IsNullOrEmpty(stateAnimation)) { Debug.LogError($"{name} requires a state animation."); }
            if (triggered) { currentState = 1f; targetState = 1f; }
            else { currentState = 0f; targetState = 0f; }
            animator.Play(stateAnimation, 0, currentState);
            animator.speed = 0f;
        }
    }

    private void Update()
    {
        if (canToggle)
        {
            currentState = Mathf.MoveTowards(currentState, targetState, transitionSpeed * Time.deltaTime);
            animator.Play(stateAnimation, 0, currentState);
            animator.speed = 0f;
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
            if (canToggle) { targetState = currentState; }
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
