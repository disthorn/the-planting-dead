namespace Brackeys9.Entity.Player
{
    public class PlayerMoveState : PlayerGroundedState
    {
        public PlayerMoveState(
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
                    _controller.Anim.Play("GhostMove");
                    break;

                case PlayerRobotState:
                    _controller.Anim.Play("RobotMove");
                    break;
            }
        }
    }
}
