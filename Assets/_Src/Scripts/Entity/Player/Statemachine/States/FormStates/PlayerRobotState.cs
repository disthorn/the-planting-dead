namespace Brackeys9.Entity.Player
{
    public class PlayerRobotState : PlayerState
    {
        public PlayerRobotState(
            EntityStatemachine statemachine,
            PlayerData data,
            PlayerController controller
        ) : base(statemachine, data, controller) { }

        public override void Enter()
        {
            base.Enter();

            _controller.Anim.runtimeAnimatorController = _controller.RobotAnim;
        }
    }
}
