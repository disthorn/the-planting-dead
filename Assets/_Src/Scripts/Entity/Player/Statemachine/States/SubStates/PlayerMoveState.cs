using UnityEngine;

namespace Brackeys9.Entity.Player
{
    public class PlayerMoveState : PlayerGroundedState
    {
        public PlayerMoveState(
            EntityStatemachine statemachine,
            PlayerData data,
            PlayerController controller
        ) : base(statemachine, data, controller) { }

        public override void Enter()
        {
            base.Enter();

            switch (_controller.FormStatemachine.State)
            {
                case PlayerGhostState:
                    _controller.Anim.Play("GhostMove");
                    break;

                case PlayerRobotState:
                    _controller.Anim.Play("RobotMove");
                    break;

                case PlayerCarryState:
                    _controller.Anim.Play("CarryMove");
                    break;
            }
        }

        public override void LogicUpdate()
        {
            base.LogicUpdate();

            Turn();
        }

        private void Turn()
        {
            if (_controller.Input.InputX == 0 || !(Mathf.Abs(_controller.velocity.x) > 0.01f))
                return;

            if (
                (int)Mathf.Sign(_controller.Input.InputX) == (int)Mathf.Sign(_controller.velocity.x)
            )
                return;

            switch (_controller.FormStatemachine.State)
            {
                case PlayerGhostState:
                    _controller.Anim.Play("GhostTurn");
                    break;

                case PlayerRobotState:
                    _controller.Anim.Play("RobotTurn");
                    break;

                case PlayerCarryState:
                    _controller.Anim.Play("CarryTurn");
                    break;
            }
        }
    }
}
