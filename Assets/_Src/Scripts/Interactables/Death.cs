using System.Collections.Generic;
using Brackeys9.Entity;
using Brackeys9.Entity.Player;
using UnityEngine;

namespace Brackeys9
{
    public class Death : MonoBehaviour
    {
        private List<GameObject> _robotsToKill = new List<GameObject>();

        private List<GameObject> _playersToKill = new List<GameObject>();

        private void OnTriggerEnter2D(Collider2D col)
        {
            if (col.CompareTag("Robot"))
            {
                _robotsToKill.Add(col.gameObject);

                foreach (var robot in _robotsToKill)
                {
                    robot.GetComponent<RobotOff>().Destroy();
                }

                _robotsToKill.Remove(col.gameObject);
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
