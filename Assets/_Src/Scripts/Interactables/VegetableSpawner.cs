using System;
using Brackeys9.Entity;
using UnityEngine;

namespace Brackeys9
{
    public class VegetableSpawner : MonoBehaviour
    {
        [SerializeField]
        private SpriteRenderer _sprite;

        [SerializeField]
        private FMODUnity.EventReference _pop;

        private void Awake()
        {
            if (_sprite == null)
            {
                _sprite = GameObject
                    .FindGameObjectWithTag("Vegetable")
                    .GetComponent<SpriteRenderer>();
            }
        }

        private void DisableInteraction()
        {
            if (_sprite == null)
                return;

            _sprite.GetComponent<Vegetable>().canInteract = false;
        }

        private void MakeSpriteVisible()
        {
            if (_sprite == null)
                return;

            _sprite.GetComponent<Vegetable>().canInteract = true;
            _sprite.enabled = true;
        }

        private void PlaySound()
        {
            FMODUnity.RuntimeManager.PlayOneShot(_pop);
        }
    }
}
