// using UnityEngine;
// using Unity.Cinemachine;

// public class ExtendCameraBounds : MonoBehaviour
// {
//     public BoxCollider2D bounds;
//     public CinemachineConfiner2D confiner;
//     public Transform player;

//     public float extendAt = 20f;
//     public float extendBy = 100f;

//     void Update()
//     {
//         float playerX =
//             bounds.transform.InverseTransformPoint(player.position).x;

//         float rightEdge = bounds.offset.x + bounds.size.x / 2f;

//         if (playerX >= rightEdge - extendAt)
//         {
//             Vector2 size = bounds.size;
//             Vector2 offset = bounds.offset;

//             size.x += extendBy;
//             offset.x += extendBy / 2f;

//             bounds.size = size;
//             bounds.offset = offset;

//             confiner.InvalidateBoundingShapeCache();
//         }
//     }
// }