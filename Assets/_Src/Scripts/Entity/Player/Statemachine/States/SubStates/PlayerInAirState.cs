namespace Brackeys9.Entity.Player
{
    public class PlayerInAirState : PlayerState
    {
        public PlayerInAirState(
            EntityStatemachine statemachine,
            PlayerData data,
            PlayerController controller,
            string animationName
        ) : base(statemachine, data, controller, animationName) { }

        public override void Enter()
        {
            base.Enter();

            switch (_controller.FormStatemachine.State)
            {
                case PlayerGhostState:
                    _controller.Anim.Play("GhostJump");
                    break;

                case PlayerRobotState:
                    _controller.Anim.Play("RobotIdle");
                    break;
            }
        }

        public override void LogicUpdate()
        {
            base.LogicUpdate();

            _controller.CalculateVelocity(PlayerData.airAcceleration);

            if (!_controller.Input.JumpInputStop)
                return;
            if (_controller.velocity.y > _data.minJumpVelocity)
            {
                _controller.SetVelocityY(_data.minJumpVelocity);
            }

            // switch (_controller.FormStatemachine.State)
            // {
            //     case PlayerGhostState:
            //         switch (_controller.velocity.y)
            //         {
            //             case >= 0:
            //                 if (_controller.Anim.CurrentClipName() != "GhostJump")
            //                 {
            //                     _controller.Anim.Play("GhostJump");
            //                 }
            //                 break;
            //             case < 0:
            //                 if (_controller.Anim.CurrentClipName() != "GhostFall")
            //                 {
            //                     _controller.Anim.Play("GhostFall");
            //                 }
            //                 break;
            //         }
            //         break;
            //
            //     case PlayerRobotState:
            //         _controller.Anim.Play("RobotIdle");
            //         break;
            // }
        }
    }
}
