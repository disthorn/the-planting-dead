using UnityEngine;

namespace Brackeys9.Entity
{
    public class Vegetable : EntityRaycastController, IInteractable, IMovable
    {
        public Sprite highlightSprite;
        public Sprite sprite;

        private SpriteRenderer _sprite;

        public bool doPhysics = true;

        [SerializeField]
        private VegetableSpawner _spawner;

        [SerializeField]
        private Vector2 _spawnPoint;

        [SerializeField]
        private Vector2 _offset;

        public CollisionInfo Coll;

        public Vector2 velocity;

        public LayerMask collisionMask;

        private Rigidbody2D _rb;

        public bool canInteract { get; set; }

        private void Start()
        {
            if (_spawner == null)
                return;

            _rb = GetComponent<Rigidbody2D>();

            _spawnPoint = (Vector2)_spawner.transform.position + _offset;

            _sprite = GetComponent<SpriteRenderer>();

            canInteract = true;
        }

        protected void FixedUpdate()
        {
            if (!doPhysics)
                return;

            ApplyGravity();

            Move(velocity * Time.fixedDeltaTime, false);

            RestrictVelocity();
        }

        public void Highlight()
        {
            _sprite.sprite = highlightSprite;
        }

        public void DeHighlight()
        {
            _sprite.sprite = sprite;
        }

        public void Move(Vector2 velocity, bool standingOnPlatform)
        {
            UpdateRaycastOrigins();
            Coll.Reset();
            Coll.velocityOld = velocity;

            if (Mathf.Abs(velocity.x) > 0.01f)
                Coll.faceDir = (int)Mathf.Sign(velocity.x);

            HorizontalCollision(ref velocity);

            if (velocity.y != 0)
                VerticalCollision(ref velocity);

            transform.Translate(velocity);
        }

        private void ApplyGravity()
        {
            if (velocity.y >= 0)
            {
                velocity.y -= (33f * Time.fixedDeltaTime);
            }
            else
            {
                velocity.y -= (33f * 1.5f * Time.fixedDeltaTime);
            }
        }

        private void RestrictVelocity()
        {
            if (Coll.above)
            {
                velocity.y = 0;
            }

            if (Coll.below)
            {
                velocity = Vector2.zero;
            }

            if (velocity.y < -30)
                velocity.y = -30;
        }

        private void HorizontalCollision(ref Vector2 velocity)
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

                velocity.x = (hit.distance - _skinWidth) * dirX;
                rayLength = hit.distance;

                Coll.left = dirX == -1;
                Coll.right = dirX == 1;
            }
        }

        private void VerticalCollision(ref Vector2 velocity)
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

                Coll.below = dirY == -1;
                Coll.above = dirY == 1;
            }
        }

        public void Destroy()
        {
            Respawn();
            velocity = Vector2.zero;
        }

        public void Respawn()
        {
            if (_spawner == null)
                return;

            transform.position = _spawnPoint;
            _sprite.enabled = false;
            _sprite.flipX = false;
            _spawner.GetComponent<Animator>().Play("VegetableSpawnerSpawn");
        }

        private void SetVisible()
        {
            _sprite.enabled = true;
        }

        public struct CollisionInfo
        {
            public int faceDir;

            public bool below,
                above;
            public bool left,
                right;

            public Vector2 velocityOld;

            public void Reset()
            {
                above = below = false;
                left = right = false;
            }
        }
    }
}
