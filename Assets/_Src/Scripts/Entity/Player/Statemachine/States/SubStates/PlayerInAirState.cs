using UnityEngine;

namespace Brackeys9.Entity.Player
{
    public class PlayerInAirState : PlayerState
    {
        public PlayerInAirState(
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
                    _controller.Anim.Play("GhostFall");
                    break;

                case PlayerRobotState:
                    _controller.Anim.Play("RobotFall");
                    break;

                case PlayerCarryState:
                    _controller.Anim.Play("CarryFall");
                    break;
            }
        }

        public override void LogicUpdate()
        {
            base.LogicUpdate();

            CornerCorrection();

            if (_controller.FormStatemachine.State == _controller.GhostState)
            {
                switch (_controller.velocity.y)
                {
                    case >= 0:
                        if (_controller.Anim.CurrentClipName() != "GhostJump")
                        {
                            _controller.Anim.Play("GhostJump");
                        }
                        break;
                    case < 0:
                        if (_controller.Anim.CurrentClipName() != "GhostFall")
                        {
                            _controller.Anim.Play("GhostFall");
                        }
                        break;
                }
            }

            if (_controller.canMove)
            {
                _controller.CalculateVelocity(PlayerData.airAcceleration);

                if (!_controller.Input.JumpInputStop)
                    return;

                if (_controller.velocity.y > _data.minJumpVelocity)
                {
                    _controller.SetVelocityY(_data.minJumpVelocity);
                }
            }
            else
            {
                _controller.SetVelocityX(0f);
            }
        }

        private void CornerCorrection()
        {
            var distanceToMove = _controller.Coll.CornerCorrectionDistance();

            if (distanceToMove != 0f)
            {
                _controller.isCornerCorrecting = true;
                _controller.CornerCorrect(distanceToMove);
            }
            else
            {
                _controller.Coll.canCornerCorrect = true;
                _controller.isCornerCorrecting = false;
            }
        }
    }
}
