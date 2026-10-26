using UnityEngine;

public class DemonInteractionHandler : MonoBehaviour
{
    private void OnTriggerEnter()
    {
        // figure out what was touched
    }

    private void HandlePlayerInteraction()
    {
        //playerCollisions - start event / burn / scare / hit
    }

    private void HandleDynamicObstacleInteraction()
    {
        //DynamicObstacles - destroy / reset - onfire?
    }

    private void HandleHoldableInteraction()
    {
        //Throw other holdables / on fire
    }

    private void HandleDecorativeInteraction()
    {
        //Destroy decorative interactables / throw them on fire
    }
}
