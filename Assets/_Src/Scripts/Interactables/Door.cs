using System;
using UnityEngine;

namespace Brackeys9
{
    public class Door : MonoBehaviour
    {
        private BoxCollider2D _bc;

        private Vector2 _startPoint = Vector2.zero;

        private Vector2 _endPoint = new Vector2(0f, 3f);

        private Vector2 _nextPos;

        [SerializeField]
        private Transform _door;

        [SerializeField]
        private float _speed;

        [Range(0, 2)]
        [SerializeField]
        private float _easeAmount;

        [SerializeField]
        private AnimationCurve _curve;

        private float _current,
            _target;

        private float _percentBetweenWaypoints;

        private void Awake()
        {
            _bc = GetComponent<BoxCollider2D>();

            _nextPos = Vector2.zero;
        }

        private void FixedUpdate()
        {
            _current = Mathf.MoveTowards(_current, _target, _speed * Time.fixedDeltaTime);

            _door.localPosition = Vector3.Lerp(Vector3.zero, _nextPos, _curve.Evaluate(_current));
        }

        public void Open()
        {
            _target = _target == 0 ? 1 : 0;

            _nextPos = _endPoint;

            DisableCollision();
        }

        public void Close()
        {
            _target = _target == 0 ? 1 : 0;

            _nextPos = _startPoint;

            EnableCollision();
        }

        private float Ease(float x)
        {
            var a = _easeAmount + 1;
            return Mathf.Pow(x, a) / (Mathf.Pow(x, a) + Mathf.Pow(1 - x, a));
        }

        private Vector2 CalculateMovement()
        {
            var distanceBetweenWaypoints = Vector2.Distance(_startPoint, _endPoint);

            _percentBetweenWaypoints += Time.deltaTime * _speed / distanceBetweenWaypoints;
            _percentBetweenWaypoints = Mathf.Clamp01(_percentBetweenWaypoints);
            var easedPercentBetweenWaypoints = Ease(_percentBetweenWaypoints);

            var newPos = Vector3.Lerp(_startPoint, _endPoint, easedPercentBetweenWaypoints);

            if (_percentBetweenWaypoints >= 1)
            {
                _percentBetweenWaypoints = 0;
            }

            return newPos;
        }

        public void DisableCollision() => _bc.enabled = false;

        public void EnableCollision() => _bc.enabled = true;
    }
}
