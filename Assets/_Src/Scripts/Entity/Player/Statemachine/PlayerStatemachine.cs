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

            switch (State)
            {
                case PlayerGroundedState:
                    if (_controller.FormStatemachine.State == _controller.GhostState)
                    {
                        if (
                            _input.JumpInput
                            && _controller.Data.hangTimeCounter > 0f
                            && _controller.velocity.y == 0
                            && _controller.canMove
                        )
                        {
                            ChangeState(_controller.JumpState);
                        }
                    }

                    if (!_collision.Coll.below)
                    {
                        ChangeState(_controller.InAirState);
                    }

                    if (!_controller.canMove)
                    {
                        ChangeState(_controller.IdleState);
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
                    if (_input.InputX != 0 && _controller.canMove)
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
                            && _controller.canMove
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

                        if (
                            _controller.velocity.y < 0.01f
                            && Time.time - _controller.InAirState.startTime > 0.05f
                        )
                        {
                            _controller.ParticleSystem.Play();
                            _controller.Audio.OnLand();
                        }
                    }
                    break;
                case PlayerJumpState:
                    break;
            }
        }
    }
}
