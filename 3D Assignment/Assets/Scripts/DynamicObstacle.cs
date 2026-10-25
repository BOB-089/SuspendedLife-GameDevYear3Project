using UnityEngine;

public class DynamicObstacle : MonoBehaviour
{
    [SerializeField] private GameObject impactCollider;
    private Animator animator;
    private bool triggered = false;

    private void Awake()
    {
        animator = GetComponent<Animator>();
        ChildTriggerListener listener = impactCollider.AddComponent<ChildTriggerListener>();
        listener.obstacle = this;
    }

    public void Trigger()
    {
        if (triggered) return;
        Debug.Log("triggered");
        triggered = true;
        animator.speed = 1f;
        animator.SetTrigger("Trigger");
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
        else { animator.speed = 0f; }
    }

    private class ChildTriggerListener : MonoBehaviour
    {
        public DynamicObstacle obstacle;

        private void OnTriggerEnter(Collider other)
        {
            if (obstacle.triggered && obstacle.animator.speed > 0f)
            {
                obstacle.HandleImpact(other);
            }
        }
    }
}
