using UnityEngine;

namespace Brackeys9.Entity.Player
{
    public class PlayerIdleState : PlayerGroundedState
    {
        private bool _shouldLookAround;
        private bool _shouldWonder;

        private bool _shouldGlitch;
        private bool _shouldShrug;

        private bool _shouldBall;
        private bool _shouldTapFoot;

        private float _minTime;
        private float _maxTime;

        public PlayerIdleState(
            EntityStatemachine statemachine,
            PlayerData data,
            PlayerController controller
        ) : base(statemachine, data, controller) { }

        public override void Enter()
        {
            base.Enter();

            _shouldLookAround = true;
            _shouldWonder = true;

            _shouldGlitch = true;
            _shouldShrug = true;

            _shouldTapFoot = true;
            _shouldBall = true;

            _minTime = Random.Range(3f, 7f);
            _maxTime = Random.Range(9f, 15f);

            switch (_controller.FormStatemachine.State)
            {
                case PlayerGhostState:
                    _controller.Anim.Play("GhostIdle");
                    break;

                case PlayerRobotState:
                    _controller.Anim.Play("RobotIdle");
                    break;

                case PlayerCarryState:
                    _controller.Anim.Play("CarryIdle");
                    break;
            }
        }

        private void IdleAnims()
        {
            if (_controller.FormStatemachine.State == _controller.GhostState)
            {
                if (Time.time - startTime > _minTime && _shouldGlitch)
                {
                    _controller.Anim.Play("GhostIdle2");
                    _shouldGlitch = false;
                }
                else if (Time.time - startTime > _maxTime && _shouldShrug)
                {
                    _controller.Anim.Play("GhostIdle2");
                    _shouldShrug = false;
                }
            }
            else if (_controller.FormStatemachine.State == _controller.RobotState)
            {
                if (Time.time - startTime > _minTime && _shouldLookAround)
                {
                    _controller.Anim.Play("RobotIdle2");
                    _shouldLookAround = false;
                }
                else if (Time.time - startTime > _maxTime && _shouldWonder)
                {
                    _controller.Anim.Play("RobotIdle3");
                    _shouldWonder = false;
                }
            }
            else if (_controller.FormStatemachine.State == _controller.CarryState)
            {
                if (Time.time - startTime > _minTime && _shouldTapFoot)
                {
                    _controller.Anim.Play("CarryIdle2");
                    _shouldTapFoot = false;
                }
                if (Time.time - startTime > _maxTime && _shouldBall)
                {
                    _controller.Anim.Play("CarryIdle3");
                    _shouldBall = false;
                }
            }
        }

        public override void LogicUpdate()
        {
            base.LogicUpdate();

            IdleAnims();
        }
    }
}
