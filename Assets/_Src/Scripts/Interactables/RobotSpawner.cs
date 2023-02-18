using Brackeys9.Entity;
using UnityEngine;

namespace Brackeys9
{
    public class RobotSpawner : MonoBehaviour
    {
        public bool isFacingLeft;

        [SerializeField]
        private SpriteRenderer _sprite;

        public void SpawnAnimation()
        {
            GetComponent<Animator>()
                .Play(!isFacingLeft ? "RobotSpawnerSpawn" : "RobotSpawnerSpawnLeft");
        }

        private void DisableInteraction()
        {
            if (_sprite == null)
                return;

            _sprite.GetComponent<RobotOff>().canInteract = false;
        }

        private void MakeSpriteVisible()
        {
            if (_sprite == null)
                return;

            _sprite.GetComponent<RobotOff>().canInteract = true;
            _sprite.enabled = true;
        }
    }
}
