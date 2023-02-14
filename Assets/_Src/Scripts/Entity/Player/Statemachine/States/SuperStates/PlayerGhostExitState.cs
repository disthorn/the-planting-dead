using UnityEngine;

namespace Brackeys9.Entity.Player
{
    public class PlayerGhostExitState : PlayerState
    {
        public PlayerGhostExitState(
            EntityStatemachine statemachine,
            PlayerData data,
            PlayerController controller,
            string animationName
        ) : base(statemachine, data, controller, animationName) { }

        public override void Enter()
        {
            base.Enter();

            _controller.isTransitioning = true;

            if (_controller.GhostState.Robot == null)
                return;

            _controller.Coll.Coll.faceDir = _controller.GhostState.IsRobotFlipped switch
            {
                true => -1,
                false => 1
            };

            _controller.SetVelocityZero();

            _controller.Anim.Play("GhostExit");
        }
    }
}
