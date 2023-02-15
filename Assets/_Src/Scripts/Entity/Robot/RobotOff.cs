using System;
using UnityEngine;

namespace Brackeys9.Entity
{
    public class RobotOff : MonoBehaviour, IDestructable
    {
        public Sprite highlightSprite;
        public Sprite sprite;

        private SpriteRenderer _sprite;

        [SerializeField]
        private RobotSpawner _spawner;

        [SerializeField]
        private Vector2 _spawnPoint;

        private Vector2 _offset = new Vector2(0, 1f);

        private void Start()
        {
            _sprite = GetComponent<SpriteRenderer>();

            if (_spawner == null)
                return;

            _spawnPoint = (Vector2)_spawner.transform.position + _offset;
        }

        public void Destroy()
        {
            Respawn();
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
    }
}
