using FMOD;
using UnityEngine;
using FMODUnity;

namespace Brackeys9.Entity.Player
{
    public class PlayerAudioController : MonoBehaviour
    {
        private PlayerCollision _coll;

        [SerializeField]
        private EventReference _footstep;

        [SerializeField]
        private EventReference _jump;

        [SerializeField]
        private EventReference _land;

        [SerializeField]
        private EventReference _throw;

        [SerializeField]
        private EventReference _robot;

        [SerializeField]
        private EventReference _robotOff;

        private void Awake()
        {
            _coll = GetComponent<PlayerCollision>();
        }

        public void OnRobotOff()
        {
            RuntimeManager.PlayOneShot(_robotOff);
        }

        public void OnRobot()
        {
            RuntimeManager.PlayOneShot(_robot);
        }

        public void OnFootstep()
        {
            var footstep = RuntimeManager.CreateInstance(_footstep);

            footstep.setParameterByName(nameof(Material), _coll.Material);
            footstep.start();
            footstep.release();
        }

        public void OnThrow()
        {
            RuntimeManager.PlayOneShot(_throw);
        }

        public void OnJump()
        {
            RuntimeManager.PlayOneShot(_jump);
        }

        public void OnLand()
        {
            var land = RuntimeManager.CreateInstance(_land);

            land.setParameterByName(nameof(Material), _coll.Material);
            land.start();
            land.release();
        }

        private void OnDestroy()
        {
            var playerBus = RuntimeManager.GetBus("bus:/player");
            playerBus.stopAllEvents(FMOD.Studio.STOP_MODE.IMMEDIATE);
        }
    }
}
