using Brackeys9.Entity.Player.Input;

namespace Brackeys9.Entity.Player
{
    public class PlayerFormStatemachine : EntityStatemachine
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
                case PlayerGhostState:
                    if (_controller.GhostState.IsNextToRobot)
                    {
                        if (
                            _input.InteractInput
                            && _controller.Statemachine.State != _controller.GhostExitState
                        )
                        {
                            // _input.SetInteractInputFalse();

                            if (_controller.isTransitioning)
                                return;

                            _controller.Statemachine.ChangeState(_controller.GhostExitState);
                        }
                    }
                    // else
                    // {
                    //     if (_input.InteractInput)
                    //     {
                    //         _input.SetInteractInputFalse();
                    //     }
                    // }

                    break;

                case PlayerRobotState:
                    if (_controller.RobotState.IsNextToPlant)
                    {
                        if (
                            _input.JumpInput
                            && _controller.Statemachine.State != _controller.RobotExitState
                        )
                        {
                            // _input.SetJumpInputFalse();

                            if (_controller.isTransitioning)
                                return;

                            _controller.Statemachine.ChangeState(_controller.PickUpState);
                        }
                    }

                    if (_input.InteractInput)
                    {
                        // _input.SetInteractInputFalse();

                        if (_controller.isTransitioning)
                            return;

                        _controller.Statemachine.ChangeState(_controller.RobotExitState);
                    }

                    break;

                case PlayerCarryState:
                    if (_input.JumpInput)
                    {
                        // _input.SetJumpInputFalse();

                        if (_controller.isTransitioning)
                            return;

                        _controller.Statemachine.ChangeState(_controller.PlaceDownState);
                    }

                    if (_input.InteractInput)
                    {
                        // _input.SetInteractInputFalse();

                        if (_controller.isTransitioning)
                            return;

                        ChangeState(_controller.RobotState);
                        _controller.Statemachine.ChangeState(_controller.RobotExitState);
                    }
                    break;
            }
        }
    }
}
