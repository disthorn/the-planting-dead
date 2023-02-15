namespace Brackeys9.Entity.Player
{
    public class PlayerCarryState : PlayerState
    {
        public PlayerCarryState(
            EntityStatemachine statemachine,
            PlayerData data,
            PlayerController controller
        ) : base(statemachine, data, controller) { }

        public override void Enter()
        {
            base.Enter();

            _controller.Anim.runtimeAnimatorController = _controller.CarryAnim;
            _controller.SetVelocityZero();
        }
    }
}
