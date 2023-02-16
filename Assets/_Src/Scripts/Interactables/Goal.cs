using UnityEngine;
using Brackeys9.Entity;

namespace Brackeys9
{
    public class Goal : MonoBehaviour
    {
        [SerializeField]
        private Vegetable _vegetable;

        private SpriteRenderer _sprite;

        [SerializeField]
        private Animator _anim;

        private void Awake()
        {
            _sprite = _vegetable.GetComponent<SpriteRenderer>();
        }

        private void MakeSpriteInvisible()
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

            MakeSpriteInvisible();

            _vegetable.GetComponent<BoxCollider2D>().enabled = false;

            _anim.Play("GoalFinishLevel");
        }
    }
}
