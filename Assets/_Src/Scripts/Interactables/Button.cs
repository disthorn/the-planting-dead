using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Brackeys9
{
    public class Button : MonoBehaviour
    {
        [SerializeField]
        private UnityEvent _PressedDown;

        [SerializeField]
        private UnityEvent _PressedUp;

        private BoxCollider2D _bc;

        private HashSet<Collider2D> _colls;

        [SerializeField]
        private Sprite _upSprite;

        [SerializeField]
        private Sprite _downSprite;

        private SpriteRenderer _sprite;

        private void Awake()
        {
            _sprite = GetComponent<SpriteRenderer>();
            _colls = new HashSet<Collider2D>();
            _bc = GetComponent<BoxCollider2D>();
        }

        private void OnTriggerEnter2D(Collider2D col)
        {
            if (
                !col.CompareTag("Player")
                && !col.CompareTag("Vegetable")
                && !col.CompareTag("Robot")
            )
                return;

            if (_colls.Count == 0)
            {
                _PressedDown.Invoke();
                _sprite.sprite = _downSprite;
            }

            if (!_colls.Contains(col))
            {
                _colls.Add(col);
            }
        }

        private void OnTriggerExit2D(Collider2D col)
        {
            if (
                !col.CompareTag("Player")
                && !col.CompareTag("Vegetable")
                && !col.CompareTag("Robot")
            )
                return;

            if (_colls.Contains(col))
            {
                _colls.Remove(col);
            }

            if (_colls.Count == 0)
            {
                _PressedUp.Invoke();
                _sprite.sprite = _upSprite;
            }
        }

        private void OnDisable()
        {
            _PressedDown.RemoveAllListeners();
            _PressedUp.RemoveAllListeners();
        }
    }
}
