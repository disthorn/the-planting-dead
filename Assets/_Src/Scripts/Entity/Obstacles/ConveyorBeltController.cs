using System.Collections.Generic;
using UnityEngine;

namespace Brackeys9.Entity
{
    public class ConveyorBeltController : EntityRaycastController
    {
        [SerializeField]
        private LayerMask _passengerMask;

        [Range(-1, 1)]
        [SerializeField]
        private int _dir;

        private const float _speed = 0.06f;

        private float _velocity;

        private List<PassengerMovement> passengerMovement;

        private Dictionary<Transform, IMovable> _passengerDictionary =
            new Dictionary<Transform, IMovable>();

        public override void Update()
        {
            base.Update();

            UpdateRaycastOrigins();
        }

        private void FixedUpdate()
        {
            _velocity = _speed * _dir * Time.fixedDeltaTime;

            CalculatePassengerMovement(_speed * _dir);

            MovePassengers(true);
            MovePassengers(false);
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

        private void CalculatePassengerMovement(float velocity)
        {
            var movedPassengers = new HashSet<Transform>();
            passengerMovement = new List<PassengerMovement>();

            var rayLength = Mathf.Abs(velocity) + _skinWidth;

            for (var i = 0; i < _verticalRayCount; i++)
            {
                var rayOrigin = _raycastOrigins.topLeft;
                rayOrigin += Vector2.right * (_verticalRaySpacing * i);
                var hits = Physics2D.RaycastAll(rayOrigin, Vector2.up, rayLength, _passengerMask);

                foreach (var hit in hits)
                {
                    if (!hit || hit.distance == 0)
                        continue;

                    if (movedPassengers.Contains(hit.transform))
                        continue;

                    movedPassengers.Add(hit.transform);

                    passengerMovement.Add(
                        new PassengerMovement(
                            hit.transform,
                            new Vector3(velocity, default),
                            true,
                            true
                        )
                    );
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
    }
}
