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
                            && _controller.robot.GetComponent<IInteractable>().canInteract
                        )
                        {
                            if (_controller.isTransitioning)
                                return;

                            _controller.Statemachine.ChangeState(_controller.GhostExitState);
                        }
                    }

                    break;

                case PlayerRobotState:
                    if (_controller.RobotState.IsNextToPlant)
                    {
                        if (
                            _input.JumpInput
                            && _controller.Statemachine.State != _controller.RobotExitState
                            && _controller.plant.GetComponent<IInteractable>().canInteract
                        )
                        {
                            if (_controller.isTransitioning)
                                return;

                            _controller.Statemachine.ChangeState(_controller.PickUpState);
                        }
                    }

                    if (_input.InteractInput)
                    {
                        if (_controller.isTransitioning)
                            return;

                        _controller.Statemachine.ChangeState(_controller.RobotExitState);
                    }

                    break;

                case PlayerCarryState:
                    if (_input.JumpInput)
                    {
                        if (_controller.isTransitioning)
                            return;

                        _controller.Statemachine.ChangeState(_controller.PlaceDownState);
                    }
                    else if (_input.InteractInput)
                    {
                        if (_controller.isTransitioning)
                            return;

                        _controller.DropPlant();
                        ChangeState(_controller.RobotState);
                        _controller.Statemachine.ChangeState(_controller.RobotExitState);
                    }
                    else if (_input.ThrowInput)
                    {
                        if (_controller.isTransitioning)
                            return;

                        ChangeState(_controller.ThrowState);
                    }
                    break;
            }
        }
    }
}
