using UnityEngine;
using FMODUnity;

namespace Brackeys9.Entity.Player
{
    public class PlayerAudioController : MonoBehaviour
    {
        [SerializeField]
        private EventReference _footstep;

        public void OnFootstep()
        {
            AudioController.PlaySound(_footstep, transform.position);
        }
    }
}
