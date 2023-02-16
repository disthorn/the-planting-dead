using System.Collections.Generic;
using UnityEngine;

namespace Brackeys9.Entity.Player
{
    public class PlayerCollision : EntityRaycastController
    {
        public CollisionInfo Coll;

        public LayerMask collisionMask;

        public float highlightRayLength;

        [SerializeField]
        private LayerMask _robotMask;

        [SerializeField]
        private LayerMask _plantMask;

        [SerializeField]
        private LayerMask _highlightMask;

        public void HorizontalCollision(ref Vector2 velocity)
        {
            var dirX = Coll.faceDir;
            var rayLength = Mathf.Abs(velocity.x) + _skinWidth;

            if (Mathf.Abs(velocity.x) < (_skinWidth))
            {
                rayLength = 2 * _skinWidth;
            }

            for (var i = 0; i < _horizontalRayCount; i++)
            {
                var rayOrigin =
                    (dirX == -1) ? _raycastOrigins.bottomLeft : _raycastOrigins.bottomRight;

                rayOrigin += Vector2.up * (_horizontalRaySpacing * i);
                var hit = Physics2D.Raycast(
                    rayOrigin,
                    Vector2.right * dirX,
                    rayLength,
                    collisionMask
                );

                Debug.DrawRay(rayOrigin, Vector2.right * dirX, Color.green);

                if (!hit)
                    continue;

                if (hit.distance == 0)
                    return;

                var slopeAngle = Vector2.Angle(hit.normal, Vector2.up);

                if (i == 0 && slopeAngle <= 80f)
                {
                    if (Coll.descendingSlope)
                    {
                        Coll.descendingSlope = false;
                        velocity = Coll.velocityOld;
                    }

                    float distToSlope = 0;
                    if (Mathf.Abs(slopeAngle - Coll.slopeAngleOld) > 0.01f)
                    {
                        distToSlope = hit.distance - _skinWidth;
                        velocity.x -= distToSlope * dirX;
                    }

                    ClimbSlope(ref velocity, slopeAngle, hit.normal);
                    velocity.x += distToSlope * dirX;
                }

                if (Coll.climbingSlope && !(slopeAngle > 80f))
                    continue;

                velocity.x = (hit.distance - _skinWidth) * dirX;
                rayLength = hit.distance;

                if (Coll.climbingSlope)
                {
                    velocity.y = Mathf.Tan(Coll.slopeAngle * Mathf.Deg2Rad) * Mathf.Abs(velocity.x);
                }

                Coll.left = dirX == -1;
                Coll.right = dirX == 1;
            }
        }

        public void VerticalCollision(ref Vector2 velocity)
        {
            var dirY = (int)Mathf.Sign(velocity.y);
            var rayLength = Mathf.Abs(velocity.y) + _skinWidth;

            for (var i = 0; i < _verticalRayCount; i++)
            {
                var rayOrigin = (dirY == -1) ? _raycastOrigins.bottomLeft : _raycastOrigins.topLeft;

                rayOrigin += Vector2.right * (_verticalRaySpacing * i + velocity.x);
                var hit = Physics2D.Raycast(rayOrigin, Vector2.up * dirY, rayLength, collisionMask);

                Debug.DrawRay(rayOrigin, Vector2.up * dirY, Color.green);

                if (!hit)
                    continue;

                velocity.y = (hit.distance - _skinWidth) * dirY;
                rayLength = hit.distance;

                if (Coll.climbingSlope)
                {
                    velocity.x =
                        velocity.y
                        / Mathf.Tan(Coll.slopeAngle * Mathf.Deg2Rad)
                        * Mathf.Sign(velocity.x);
                }

                Coll.below = dirY == -1;
                Coll.above = dirY == 1;
            }

            if (!Coll.climbingSlope)
                return;

            {
                var dirX = (int)Mathf.Sign(velocity.x);
                rayLength = Mathf.Abs(velocity.x) + _skinWidth;

                var rayOrigin =
                    ((dirX == -1) ? _raycastOrigins.bottomLeft : _raycastOrigins.bottomRight)
                    + Vector2.up * velocity.y;

                var hit = Physics2D.Raycast(
                    rayOrigin,
                    Vector2.right * dirX,
                    rayLength,
                    collisionMask
                );

                if (!hit)
                    return;

                var slopeAngle = Vector2.Angle(hit.normal, Vector2.up);
                if (Mathf.Abs(slopeAngle - Coll.slopeAngle) < 0.01f)
                    return;

                velocity.x = (hit.distance - _skinWidth) * dirX;
                Coll.slopeAngle = slopeAngle;
                Coll.slopeNormal = hit.normal;
            }
        }

        private void ClimbSlope(ref Vector2 velocity, float slopeAngle, Vector2 slopeNormal)
        {
            var moveDistanceX = Mathf.Abs(velocity.x);
            var moveDistanceY = Mathf.Sin(slopeAngle * Mathf.Deg2Rad) * moveDistanceX;

            if (!(velocity.y <= moveDistanceY))
                return;

            velocity.y = moveDistanceY;
            velocity.x =
                Mathf.Cos(slopeAngle * Mathf.Deg2Rad) * moveDistanceX * Mathf.Sign(velocity.x);

            Coll.below = true;
            Coll.climbingSlope = true;

            Coll.slopeAngle = slopeAngle;
            Coll.slopeNormal = slopeNormal;
        }

        public void DescendSlope(ref Vector2 velocity)
        {
            var maxSlopeHitLeft = Physics2D.Raycast(
                _raycastOrigins.bottomLeft,
                Vector2.down,
                Mathf.Abs(velocity.y) + _skinWidth,
                collisionMask
            );

            var maxSlopeHitRight = Physics2D.Raycast(
                _raycastOrigins.bottomRight,
                Vector2.down,
                Mathf.Abs(velocity.y) + _skinWidth,
                collisionMask
            );

            var dirX = (int)Mathf.Sign(velocity.x);

            var rayOrigin = (dirX == -1) ? _raycastOrigins.bottomRight : _raycastOrigins.bottomLeft;

            var hit = Physics2D.Raycast(rayOrigin, Vector2.down, Mathf.Infinity, collisionMask);

            if (!hit)
                return;

            var slopeAngle = Vector2.Angle(hit.normal, Vector2.up);
            if (slopeAngle == 0 || !(slopeAngle <= 80f))
                return;

            if ((int)Mathf.Sign(hit.normal.x) != dirX)
                return;

            if (
                !(
                    hit.distance - _skinWidth
                    <= Mathf.Tan(slopeAngle * Mathf.Deg2Rad) * Mathf.Abs(velocity.x)
                )
            )
                return;

            var moveDistance = Mathf.Abs(velocity.x);

            var descendVelocityY = Mathf.Sin(slopeAngle * Mathf.Deg2Rad) * moveDistance;

            velocity.x =
                Mathf.Cos(slopeAngle * Mathf.Deg2Rad) * moveDistance * Mathf.Sign(velocity.x);

            velocity.y -= descendVelocityY;

            Coll.slopeAngle = slopeAngle;
            Coll.descendingSlope = true;
            Coll.below = true;
            Coll.slopeNormal = hit.normal;
        }

        public RaycastHit2D RobotRaycastHit()
        {
            var rayOrigin = new Vector2(
                Coll.faceDir == 1 ? bc.bounds.max.x + 0.2f : bc.bounds.min.x - 0.2f,
                bc.bounds.center.y - 0.2f
            );

            return Physics2D.BoxCast(
                rayOrigin,
                new Vector2(0.1f, 1f),
                0f,
                Vector2.right * Coll.faceDir,
                0.4f,
                _robotMask
            );
            //return Physics2D.RaycastAll(rayOrigin, Vector2.right * Coll.faceDir, 0.8f);
        }

        public RaycastHit2D PlantRaycastHit()
        {
            var rayOrigin = new Vector2(
                Coll.faceDir == 1 ? bc.bounds.max.x + 0.2f : bc.bounds.min.x - 0.2f,
                bc.bounds.center.y - 0.2f
            );
            return Physics2D.BoxCast(
                rayOrigin,
                new Vector2(0.1f, 1f),
                0f,
                Vector2.right * Coll.faceDir,
                0.4f,
                _plantMask
            );
            //return Physics2D.RaycastAll(rayOrigin, Vector2.right * Coll.faceDir, 0.3f);
        }

        // public RaycastHit2D HighlightRaycastHit()
        // {
        //     var rayOrigin = new Vector2(
        //         Coll.faceDir == 1 ? bc.bounds.max.x + 0.2f : bc.bounds.min.x - 0.2f,
        //         bc.bounds.center.y - 0.2f
        //     );
        //     return Physics2D.Raycast(rayOrigin, Vector2.right * Coll.faceDir, highlightRayLength);
        // }

        public RaycastHit2D HighlightRaycastHit()
        {
            var rayOrigin = new Vector2(
                Coll.faceDir == 1 ? bc.bounds.max.x + 0.2f : bc.bounds.min.x - 0.2f,
                bc.bounds.center.y - 0.2f
            );

            return Physics2D.BoxCast(
                rayOrigin,
                new Vector2(0.1f, 1f),
                0f,
                Vector2.right * Coll.faceDir,
                0.4f,
                _highlightMask
            );
        }

        private void OnDrawGizmos()
        {
            var rayOrigin = new Vector2(
                Coll.faceDir == 1 ? bc.bounds.max.x + 0.2f : bc.bounds.min.x - 0.2f,
                bc.bounds.center.y - 0.2f
            );
            Gizmos.DrawCube(rayOrigin, new Vector2(0.8f, 1f));
        }

        [System.Serializable]
        public struct CollisionInfo
        {
            public int faceDir;

            public bool below,
                above;
            public bool left,
                right;

            public bool climbingSlope;
            public bool descendingSlope;

            public float slopeAngle,
                slopeAngleOld;
            public Vector2 slopeNormal;
            public Vector2 velocityOld;

            public void Reset()
            {
                above = below = false;
                left = right = false;

                climbingSlope = false;
                descendingSlope = false;

                slopeNormal = Vector2.zero;

                slopeAngleOld = slopeAngle;
                slopeAngle = 0;
            }
        }
    }
}
