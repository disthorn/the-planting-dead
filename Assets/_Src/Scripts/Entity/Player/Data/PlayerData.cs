using UnityEngine;

namespace Brackeys9.Entity.Player
{
    [CreateAssetMenu(fileName = "newPlayerData", menuName = "Data/Entity Data/Player/Player Data")]
    public class PlayerData : ScriptableObject
    {
        [Header("Jump")]
        public float minJumpVelocity;
        public float maxJumpVelocity;

        [HideInInspector]
        public float hangTimeCounter;

        public const float hangTime = 0.06f;

        public const float maxJumpHeight = 2.5f;
        public const float minJumpHeight = 0.5f;
        public const float timeToApex = 0.35f;

        public const float airAcceleration = 0.07f;
        public const float groundAcceleration = 0.05f;

        public float moveSpeed;
        public float gravity;

        [HideInInspector]
        public float velocitySmoothing;

        public LayerMask ghostCollisionMask;
        public LayerMask robotCollisionMask;
    }
}
