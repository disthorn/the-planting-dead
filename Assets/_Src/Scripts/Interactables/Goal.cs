using System;
using UnityEngine;

namespace Brackeys9
{
    public class Goal : MonoBehaviour
    {
        [SerializeField]
        private SpriteRenderer _sprite;

        public Animator anim;

        private void MakeSpriteInVisible()
        {
            if (_sprite == null)
                return;

            _sprite.enabled = false;
        }

        private void OnTriggerEnter2D(Collider2D col)
        {
            if (!col.CompareTag("Vegetable"))
                return;

            Debug.Log("WIN!");

            MakeSpriteInVisible();
        }
    }
}
