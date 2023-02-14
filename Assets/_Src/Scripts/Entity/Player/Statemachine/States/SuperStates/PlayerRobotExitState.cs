using UnityEngine;

namespace Brackeys9.Entity.Player
{
    public class PlayerRobotExitState : PlayerState
    {
        public PlayerRobotExitState(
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

            _controller.Anim.Play("RobotExit");
        }
    }
}
