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

        private void MakeSpriteVisible()
        {
            if (_sprite == null)
                return;

            _sprite.enabled = true;
        }
    }
}
