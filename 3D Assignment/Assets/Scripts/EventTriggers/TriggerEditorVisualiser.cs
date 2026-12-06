using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

[RequireComponent(typeof(BoxCollider))]
public class TriggerEditorVisualiser : MonoBehaviour
{
    public Color gizmoColor = Color.cyan;

    private void OnDrawGizmos()
    {
        var box = GetComponent<BoxCollider>();

        Gizmos.matrix = transform.localToWorldMatrix;

        Color fill = gizmoColor;
        fill.a = 0.1f;

        Gizmos.color = fill;
        Gizmos.DrawCube(box.center, box.size);

        Gizmos.color = gizmoColor;
        Gizmos.DrawWireCube(box.center, box.size);
    }
}
