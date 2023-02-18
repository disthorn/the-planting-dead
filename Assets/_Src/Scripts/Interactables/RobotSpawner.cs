using System;
using Brackeys9.Entity;
using UnityEngine;

namespace Brackeys9
{
    public class RobotSpawner : MonoBehaviour
    {
        public bool isFacingLeft;

        [SerializeField]
        private SpriteRenderer _sprite;

        private void Awake()
        {
            foreach (var robot in GameObject.FindGameObjectsWithTag("Robot"))
            {
                if (Vector2.Distance(robot.transform.position, transform.position) < 0.5f)
                {
                    _sprite = robot.GetComponent<SpriteRenderer>();
                }
            }
        }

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
