using UnityEngine;

namespace Brackeys9.Entity
{
    public class RobotOff : EntityRaycastController, IInteractable, IMovable
    {
        public Sprite highlightSprite;
        public Sprite sprite;

        private SpriteRenderer _sprite;

        public bool doPhysics = true;

        [SerializeField]
        private RobotSpawner _spawner;

        [SerializeField]
        private Vector2 _spawnPoint;

        private Vector2 _offset = new Vector2(0, 1f);

        private CollisionInfo _coll;

        private Vector2 _velocity;

        public LayerMask collisionMask;

        public bool canInteract { get; set; }

        public override void Awake()
        {
            base.Awake();

            foreach (var spawner in GameObject.FindGameObjectsWithTag("RobotSpawner"))
            {
                if (Vector2.Distance(spawner.transform.position, transform.position) < 0.5f)
                {
                    _spawner = spawner.GetComponent<RobotSpawner>();
                }
            }
        }

        protected void FixedUpdate()
        {
            if (!doPhysics)
                return;

            ApplyGravity();

            Move(_velocity * Time.fixedDeltaTime, false);

            RestrictVelocity();
        }

        private void ApplyGravity()
        {
            _velocity.y -= (66f * Time.fixedDeltaTime);
        }

        private void RestrictVelocity()
        {
            if (_coll.below || _coll.above)
                _velocity.y = 0;

            if (_velocity.y < -30)
                _velocity.y = -30;
        }

        public void Move(Vector2 velocity, bool standingOnPlatform)
        {
            UpdateRaycastOrigins();
            _coll.Reset();
            _coll.velocityOld = velocity;

            if (Mathf.Abs(velocity.x) > 0.01f)
                _coll.faceDir = (int)Mathf.Sign(velocity.x);

            HorizontalCollision(ref velocity);

            if (velocity.y != 0)
                VerticalCollision(ref velocity);

            transform.Translate(velocity);

            if (standingOnPlatform)
            {
                _coll.below = true;
            }
        }

        private void HorizontalCollision(ref Vector2 velocity)
        {
            var dirX = _coll.faceDir;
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

                _coll.left = dirX == -1;
                _coll.right = dirX == 1;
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

                _coll.below = dirY == -1;
                _coll.above = dirY == 1;
            }
        }

        private void Start()
        {
            _sprite = GetComponent<SpriteRenderer>();

            if (_spawner == null)
                return;

            _spawnPoint = (Vector2)_spawner.transform.position + _offset;

            canInteract = true;
        }

        public void Destroy()
        {
            Respawn();
            _velocity = Vector2.zero;
        }

        public void Highlight()
        {
            _sprite.sprite = highlightSprite;
        }

        public void DeHighlight()
        {
            _sprite.sprite = sprite;
        }

        public void Respawn()
        {
            if (_spawner == null)
                return;

            _sprite.flipX = _spawner.isFacingLeft;
            transform.position = _spawnPoint;
            _sprite.enabled = false;
            _spawner.SpawnAnimation();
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
