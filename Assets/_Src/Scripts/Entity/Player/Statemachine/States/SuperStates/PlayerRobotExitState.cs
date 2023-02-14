using UnityEngine;

namespace Brackeys9.Entity.Player
{
    public class PlayerRobotExitState : PlayerState
    {
        public PlayerRobotExitState(
            EntityStatemachine statemachine,
            PlayerData data,
            PlayerController controller
        ) : base(statemachine, data, controller) { }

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
