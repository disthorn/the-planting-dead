using System;
using UnityEngine;

namespace Brackeys9
{
    public class Door : MonoBehaviour
    {
        private BoxCollider2D _bc;

        private Vector2 _startPoint;

        private Vector2 _endPoint = new Vector2(0f, 3f);

        private Vector2 _nextPos;

        [SerializeField]
        private Transform _door;

        [SerializeField]
        private float _smoothAmount;

        private Vector2 _velocity;

        private void Awake()
        {
            _bc = GetComponent<BoxCollider2D>();

            _startPoint = _door.localPosition;

            _nextPos = _startPoint;
        }

        private void FixedUpdate()
        {
            _door.localPosition = Vector2.SmoothDamp(
                _door.localPosition,
                _nextPos,
                ref _velocity,
                _smoothAmount * Time.fixedDeltaTime
            );
        }

        public void Open()
        {
            _nextPos = _endPoint;

            DisableCollision();
        }

        public void Close()
        {
            _nextPos = Vector2.zero;

            EnableCollision();
        }

        public void DisableCollision() => _bc.enabled = false;

        public void EnableCollision() => _bc.enabled = true;
    }
}
