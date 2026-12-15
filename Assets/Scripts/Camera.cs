using UnityEngine;
using Cinemachine;

public class ExtendCameraBounds : MonoBehaviour
{
    public BoxCollider2D boxBounds;
    public CompositeCollider2D compositeBounds;
    public CinemachineConfiner2D confiner;
    public Transform player;

    [Header("Extension Settings")]
    public float extendAt = 5f;
    public float extendBy = 30f;

    void Start()
    {
        if (boxBounds == null || compositeBounds == null ||
            confiner == null || player == null)
        {
            Debug.LogError("Missing references!");
            enabled = false;
            return;
        }

        boxBounds.usedByComposite = true;

        compositeBounds.geometryType =
            CompositeCollider2D.GeometryType.Polygons;

        compositeBounds.generationType =
            CompositeCollider2D.GenerationType.Manual;

        confiner.m_BoundingShape2D = compositeBounds;

        RebuildBounds();
    }

    void Update()
    {
        // Player position in collider local space
        float playerX =
            boxBounds.transform.InverseTransformPoint(player.position).x;

        // Current right edge
        float rightEdge =
            boxBounds.offset.x + boxBounds.size.x / 2f;

        // Check if player is approaching the right edge
        if (playerX >= rightEdge - extendAt)
        {
            ExtendBounds();
        }
    }

    void ExtendBounds()
    {
        //Extend box collider
        Vector2 newSize = boxBounds.size;
        Vector2 newOffset = boxBounds.offset;

        newSize.x += extendBy;
        newOffset.x += extendBy / 2f;

        boxBounds.size = newSize;
        boxBounds.offset = newOffset;

        // Regenerate composite collider
        RebuildBounds();

        Debug.Log("Camera bounds extended by " + extendBy);
    }

    void RebuildBounds()
    {
        Physics2D.SyncTransforms();

        compositeBounds.GenerateGeometry();

        confiner.InvalidateCache();
    }
}