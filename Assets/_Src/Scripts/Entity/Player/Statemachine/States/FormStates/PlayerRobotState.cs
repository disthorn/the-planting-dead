namespace Brackeys9.Entity.Player
{
    public class PlayerRobotState : PlayerState
    {
        public PlayerRobotState(
            EntityStatemachine statemachine,
            PlayerData data,
            PlayerController controller,
            string animationName
        ) : base(statemachine, data, controller, animationName) { }

        public override void Enter()
        {
            base.Enter();

            _controller.Anim.runtimeAnimatorController = _controller.RobotAnim;
        }
    }
}
