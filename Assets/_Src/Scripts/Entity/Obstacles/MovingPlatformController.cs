using System.Collections.Generic;
using UnityEngine;

namespace Brackeys9.Entity
{
    public class MovingPlatformController : EntityRaycastController
    {
        [SerializeField]
        private LayerMask _passengerMask;

        [SerializeField]
        private Vector3[] _localWaypoints;
        private Vector3[] _globalWaypoints;

        [SerializeField]
        private float _speed;

        [SerializeField]
        private bool _cyclic;

        [SerializeField]
        private float _waitTime;

        [Range(0, 2)]
        [SerializeField]
        private float _easeAmount;

        private int _fromWaypointIndex;
        private float _percentBetweenWaypoints;
        private float _nextMoveTime;

        [SerializeField]
        private bool _isControlled;

        private bool _shouldMove;

        private List<PassengerMovement> passengerMovement;

        private Dictionary<Transform, IMovable> _passengerDictionary =
            new Dictionary<Transform, IMovable>();

        private bool _hasPressedButton;

        public override void Awake()
        {
            base.Awake();

            _globalWaypoints = new Vector3[_localWaypoints.Length];
            for (var i = 0; i < _localWaypoints.Length; i++)
            {
                _globalWaypoints[i] = _localWaypoints[i] + transform.position;
            }
        }

        public void ShouldMove()
        {
            _shouldMove = true;
            _hasPressedButton = true;
            Invoke(nameof(ButtonPressed), 0.1f);
        }

        private void ButtonPressed()
        {
            _hasPressedButton = false;
        }

        public override void Update()
        {
            base.Update();

            UpdateRaycastOrigins();
        }

        private void FixedUpdate()
        {
            var velocity = CalculatePlatformMovement();

            CalculatePassengerMovement(velocity);

            MovePassengers(true);
            transform.Translate(velocity);
            MovePassengers(false);
        }

        private float Ease(float x)
        {
            var a = _easeAmount + 1;
            return Mathf.Pow(x, a) / (Mathf.Pow(x, a) + Mathf.Pow(1 - x, a));
        }

        private Vector3 CalculatePlatformMovement()
        {
            if (Time.time < _nextMoveTime || (_isControlled && !_shouldMove))
            {
                return Vector3.zero;
            }

            _fromWaypointIndex %= _globalWaypoints.Length;
            var toWaypointIndex = (_fromWaypointIndex + 1) % _globalWaypoints.Length;
            var distanceBetweenWaypoints = Vector3.Distance(
                _globalWaypoints[_fromWaypointIndex],
                _globalWaypoints[toWaypointIndex]
            );

            if (_isControlled)
            {
                if (
                    Vector2.Distance(transform.position, _globalWaypoints[toWaypointIndex]) < 0.01f
                    && !_hasPressedButton
                )
                {
                    transform.position = _globalWaypoints[toWaypointIndex];
                    _shouldMove = false;
                }
            }

            _percentBetweenWaypoints += Time.deltaTime * _speed / distanceBetweenWaypoints;
            _percentBetweenWaypoints = Mathf.Clamp01(_percentBetweenWaypoints);
            var easedPercentBetweenWaypoints = Ease(_percentBetweenWaypoints);

            var newPos = Vector3.Lerp(
                _globalWaypoints[_fromWaypointIndex],
                _globalWaypoints[toWaypointIndex],
                easedPercentBetweenWaypoints
            );

            if (_percentBetweenWaypoints >= 1)
            {
                _percentBetweenWaypoints = 0;
                _fromWaypointIndex++;

                if (!_cyclic)
                {
                    if (_fromWaypointIndex >= _globalWaypoints.Length - 1)
                    {
                        _fromWaypointIndex = 0;
                        System.Array.Reverse(_globalWaypoints);
                    }
                }
                _nextMoveTime = Time.time + _waitTime;
            }

            return newPos - transform.position;
        }

        private void MovePassengers(bool beforeMovePlatform)
        {
            foreach (var passenger in passengerMovement)
            {
                if (!_passengerDictionary.ContainsKey(passenger.transform))
                {
                    _passengerDictionary.Add(
                        passenger.transform,
                        passenger.transform.GetComponent<IMovable>()
                    );
                }

                if (passenger.moveBeforePlatform == beforeMovePlatform)
                {
                    _passengerDictionary[passenger.transform].Move(passenger.velocity, true);
                }
            }
        }

        private void CalculatePassengerMovement(Vector3 velocity)
        {
            var movedPassengers = new HashSet<Transform>();
            passengerMovement = new List<PassengerMovement>();

            var directionX = Mathf.Sign(velocity.x);
            var directionY = Mathf.Sign(velocity.y);

            // Vertically moving platform
            if (velocity.y != 0)
            {
                var rayLength = Mathf.Abs(velocity.y) + _skinWidth;

                for (var i = 0; i < _verticalRayCount; i++)
                {
                    var rayOrigin =
                        (directionY == -1) ? _raycastOrigins.bottomLeft : _raycastOrigins.topLeft;
                    rayOrigin += Vector2.right * (_verticalRaySpacing * i);
                    var hits = Physics2D.RaycastAll(
                        rayOrigin,
                        Vector2.up * directionY,
                        rayLength,
                        _passengerMask
                    );

                    foreach (var hit in hits)
                    {
                        if (!hit || hit.distance == 0)
                            continue;

                        if (movedPassengers.Contains(hit.transform))
                            continue;

                        movedPassengers.Add(hit.transform);
                        var pushX = (directionY == 1) ? velocity.x : 0;
                        var pushY = velocity.y - (hit.distance - _skinWidth) * directionY;

                        passengerMovement.Add(
                            new PassengerMovement(
                                hit.transform,
                                new Vector3(pushX, pushY),
                                directionY == 1,
                                true
                            )
                        );
                    }
                }
            }

            // Horizontally moving platform
            if (velocity.x != 0)
            {
                var rayLength = Mathf.Abs(velocity.x) + _skinWidth;

                for (var i = 0; i < _horizontalRayCount; i++)
                {
                    var rayOrigin =
                        (directionX == -1)
                            ? _raycastOrigins.bottomLeft
                            : _raycastOrigins.bottomRight;
                    rayOrigin += Vector2.up * (_horizontalRaySpacing * i);
                    var hits = Physics2D.RaycastAll(
                        rayOrigin,
                        Vector2.right * directionX,
                        rayLength,
                        _passengerMask
                    );

                    foreach (var hit in hits)
                    {
                        if (!hit || hit.distance == 0)
                            continue;

                        if (!movedPassengers.Contains(hit.transform))
                        {
                            movedPassengers.Add(hit.transform);
                            var pushX = velocity.x - (hit.distance - _skinWidth) * directionX;
                            var pushY = -_skinWidth;

                            passengerMovement.Add(
                                new PassengerMovement(
                                    hit.transform,
                                    new Vector3(pushX, pushY),
                                    false,
                                    true
                                )
                            );
                        }
                    }
                }
            }

            // Passenger on top of a horizontally or downward moving platform
            if (directionY != -1 && (velocity.y != 0 || velocity.x == 0))
                return;
            {
                const float rayLength = _skinWidth * 2;

                for (var i = 0; i < _verticalRayCount; i++)
                {
                    var rayOrigin =
                        _raycastOrigins.topLeft + Vector2.right * (_verticalRaySpacing * i);
                    var hits = Physics2D.RaycastAll(
                        rayOrigin,
                        Vector2.up,
                        rayLength,
                        _passengerMask
                    );

                    foreach (var hit in hits)
                    {
                        if (!hit || hit.distance == 0)
                            continue;

                        if (movedPassengers.Contains(hit.transform))
                            continue;

                        movedPassengers.Add(hit.transform);
                        var pushX = velocity.x;
                        var pushY = velocity.y;

                        passengerMovement.Add(
                            new PassengerMovement(
                                hit.transform,
                                new Vector3(pushX, pushY),
                                true,
                                false
                            )
                        );
                    }
                }
            }
        }

        private struct PassengerMovement
        {
            public Transform transform;
            public Vector3 velocity;
            public bool standingOnPlatform;
            public bool moveBeforePlatform;

            public PassengerMovement(
                Transform _transform,
                Vector3 _velocity,
                bool _standingOnPlatform,
                bool _moveBeforePlatform
            )
            {
                transform = _transform;
                velocity = _velocity;
                standingOnPlatform = _standingOnPlatform;
                moveBeforePlatform = _moveBeforePlatform;
            }
        }

        private void OnDrawGizmos()
        {
            if (_localWaypoints == null)
                return;
            Gizmos.color = Color.red;
            const float size = .3f;

            for (var i = 0; i < _localWaypoints.Length; i++)
            {
                var globalWaypointPos =
                    (Application.isPlaying)
                        ? _globalWaypoints[i]
                        : _localWaypoints[i] + transform.position;
                Gizmos.DrawLine(
                    globalWaypointPos - Vector3.up * size,
                    globalWaypointPos + Vector3.up * size
                );
                Gizmos.DrawLine(
                    globalWaypointPos - Vector3.left * size,
                    globalWaypointPos + Vector3.left * size
                );
            }
        }
    }
}
