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
        RebuildBounds();
    }

    void Update()
    {
        float playerX = boxBounds.transform.InverseTransformPoint(player.position).x;
        float rightEdge = boxBounds.offset.x + boxBounds.size.x / 2f;

        if (playerX >= rightEdge - extendAt)
        {
            ExtendBounds();
        }
    }

    void ExtendBounds()
    {
        Vector2 size = boxBounds.size;
        Vector2 offset = boxBounds.offset;

        size.x += extendBy;
        offset.x += extendBy / 2f;

        boxBounds.size = size;
        boxBounds.offset = offset;

        RebuildBounds();
    }

    void RebuildBounds()
    {
        Physics2D.SyncTransforms();
        compositeBounds.GenerateGeometry();
        confiner.InvalidateCache();
    }
}