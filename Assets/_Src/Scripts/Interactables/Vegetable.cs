using System;
using Brackeys9.Entity.Player;
using UnityEngine;

namespace Brackeys9
{
    public class Vegetable : MonoBehaviour, IDestructable
    {
        public Sprite highlightSprite;
        public Sprite sprite;

        private SpriteRenderer _sprite;

        [SerializeField]
        private VegetableSpawner _spawner;

        [SerializeField]
        private Vector2 _spawnPoint;

        [SerializeField]
        private Vector2 _offset;

        private Rigidbody2D _rb;

        private void Start()
        {
            if (_spawner == null)
                return;

            _rb = GetComponent<Rigidbody2D>();

            _spawnPoint = (Vector2)_spawner.transform.position + _offset;

            _sprite = GetComponent<SpriteRenderer>();
        }

        public void Destroy()
        {
            Respawn();
            _rb.velocity = Vector2.zero;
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
    }
}
