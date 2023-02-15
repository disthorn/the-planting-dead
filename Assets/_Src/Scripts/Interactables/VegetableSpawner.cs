using UnityEngine;

namespace Brackeys9
{
    public class VegetableSpawner : MonoBehaviour
    {
        [SerializeField]
        private SpriteRenderer _sprite;

        private void MakeSpriteVisible()
        {
            if (_sprite == null)
                return;

            _sprite.enabled = true;
        }
    }
}
