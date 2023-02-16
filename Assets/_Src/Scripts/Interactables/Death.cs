using System.Collections.Generic;
using Brackeys9.Entity;
using Brackeys9.Entity.Player;
using UnityEngine;

namespace Brackeys9
{
    public class Death : MonoBehaviour
    {
        private List<GameObject> _objectsToKill = new List<GameObject>();

        private List<GameObject> _playersToKill = new List<GameObject>();

        private void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag("Robot") || col.CompareTag("Vegetable"))
            {
                _objectsToKill.Add(col.gameObject);

                foreach (var objectToKill in _objectsToKill)
                {
                    objectToKill.GetComponent<IInteractable>().Destroy();
                }

                _objectsToKill.Remove(col.gameObject);
            }
            else if (col.CompareTag("Player"))
            {
                _playersToKill.Add(col.gameObject);

                foreach (var player in _playersToKill)
                {
                    player.GetComponent<PlayerController>().Die();
                }

                _playersToKill.Remove(col.gameObject);
            }
        }
    }
}
