using UnityEngine;

namespace Brackeys9.Entity
{
    public class EntityRaycastController : MonoBehaviour
    {
        protected const float _skinWidth = 0.015f;

        public BoxCollider2D bc;
        protected Bounds _bounds;

        [SerializeField]
        protected int _horizontalRayCount;

        [SerializeField]
        protected int _verticalRayCount;

        protected float _horizontalRaySpacing;
        protected float _verticalRaySpacing;

        protected RaycastOrigins _raycastOrigins;

        public virtual void Awake()
        {
            bc = GetComponent<BoxCollider2D>();

            CalculateRaySpacing();
        }

        public virtual void Update()
        {
            CalculateRaySpacing();
        }

        public void UpdateRaycastOrigins()
        {
            _bounds = bc.bounds;
            _bounds.Expand(_skinWidth * -2);

            _raycastOrigins.bottomLeft = new Vector2(_bounds.min.x, _bounds.min.y);
            _raycastOrigins.bottomRight = new Vector2(_bounds.max.x, _bounds.min.y);

            _raycastOrigins.topLeft = new Vector2(_bounds.min.x, _bounds.max.y);
            _raycastOrigins.topRight = new Vector2(_bounds.max.x, _bounds.max.y);
        }

        private void CalculateRaySpacing()
        {
            var bounds = bc.bounds;
            bounds.Expand(_skinWidth * -2);

            _horizontalRayCount = Mathf.Clamp(_horizontalRayCount, 2, int.MaxValue);
            _verticalRayCount = Mathf.Clamp(_verticalRayCount, 2, int.MaxValue);

            _horizontalRaySpacing = bounds.size.y / (_horizontalRayCount - 1);
            _verticalRaySpacing = bounds.size.x / (_verticalRayCount - 1);
        }

        protected struct RaycastOrigins
        {
            public Vector2 topLeft,
                topRight;

            public Vector2 bottomLeft,
                bottomRight;
        }
    }
}
