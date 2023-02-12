using Brackeys9.Entity.Player.Input;
using UnityEngine;

namespace Brackeys9.Entity.Player
{
    public class PlayerStatemachine : EntityStatemachine
    {
        private PlayerController _controller;
        private PlayerCollision _collision;
        private PlayerInputHandler _input;

        public void Initialize(
            PlayerController controller,
            PlayerCollision collision,
            PlayerInputHandler input
        )
        {
            _controller = controller;
            _collision = collision;
            _input = input;
        }

        public override void TransitionBetweenStates()
        {
            base.TransitionBetweenStates();

            switch (_controller.FormStatemachine.State)
            {
                case PlayerGhostState:
                    break;

                case PlayerRobotState:
                    break;

                case PlayerCarryState:
                    break;
            }

            switch (State)
            {
                case PlayerGroundedState:
                    if (_controller.FormStatemachine.State == _controller.GhostState)
                    {
                        if (
                            _input.JumpInput
                            && _controller.Data.hangTimeCounter > 0f
                            && _controller.velocity.y == 0
                        )
                        {
                            ChangeState(_controller.JumpState);
                        }
                    }

                    if (!_collision.Coll.below)
                    {
                        ChangeState(_controller.InAirState);
                    }
                    break;
                case PlayerAbilityState:
                    if (!_controller.JumpState.isAbilityDone)
                        break;

                    if (_collision.Coll.below && _controller.velocity.y < 0.01f)
                    {
                        ChangeState(_controller.IdleState);
                    }
                    else
                    {
                        ChangeState(_controller.InAirState);
                    }
                    break;
            }

            switch (State)
            {
                case PlayerIdleState:
                    if (_input.InputX != 0)
                    {
                        ChangeState(_controller.MoveState);
                    }
                    else if (!_collision.Coll.below)
                    {
                        ChangeState(_controller.InAirState);
                    }
                    break;
                case PlayerMoveState:
                    if (_input.InputX == 0)
                    {
                        ChangeState(_controller.IdleState);
                    }
                    else if (!_collision.Coll.below)
                    {
                        ChangeState(_controller.InAirState);
                    }
                    break;
                case PlayerInAirState:
                    if (_controller.FormStatemachine.State == _controller.GhostState)
                    {
                        if (
                            _input.JumpInput
                            && _controller.Data.hangTimeCounter > 0f
                            && _controller.velocity.y <= 0
                        )
                        {
                            ChangeState(_controller.JumpState);
                        }
                    }

                    if (_collision.Coll.below)
                    {
                        if (Mathf.Abs(_controller.velocity.x) < 0.1)
                        {
                            ChangeState(_controller.IdleState);
                        }
                        else
                        {
                            ChangeState(_controller.MoveState);
                        }
                    }
                    break;
                case PlayerJumpState:
                    break;
            }
        }
    }
}
