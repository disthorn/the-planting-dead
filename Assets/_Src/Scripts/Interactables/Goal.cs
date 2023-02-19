using UnityEngine;
using Brackeys9.Entity;
using FMODUnity;
using UnityEngine.Events;

namespace Brackeys9
{
    public class Goal : MonoBehaviour
    {
        [SerializeField]
        private Vegetable _vegetable;

        private SpriteRenderer _sprite;

        [SerializeField]
        private Animator _anim;

        [SerializeField]
        private UnityEvent _finished;

        [SerializeField]
        private EventReference _win;

        private void Awake()
        {
            _vegetable = GameObject.FindGameObjectWithTag("Vegetable").GetComponent<Vegetable>();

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

            MakeSpriteInvisible();

            _vegetable.GetComponent<BoxCollider2D>().enabled = false;

            _anim.Play("GoalFinishLevel");

            RuntimeManager.PlayOneShot(_win);

            FinishLevel();
        }

        private void FinishLevel()
        {
            var go = GameObject.FindGameObjectWithTag("LevelManager");

            _finished.AddListener(go.GetComponent<LevelManager>().FinishLevel);
            _finished.Invoke();
            _finished.RemoveAllListeners();
        }
    }
}
