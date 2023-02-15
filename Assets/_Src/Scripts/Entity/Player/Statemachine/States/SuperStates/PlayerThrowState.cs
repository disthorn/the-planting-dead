namespace Brackeys9.Entity.Player
{
    public class PlayerThrowState : PlayerState
    {
        public PlayerThrowState(
            EntityStatemachine statemachine,
            PlayerData data,
            PlayerController controller
        ) : base(statemachine, data, controller) { }

        public override void Enter()
        {
            base.Enter();

            _controller.isTransitioning = true;

            _controller.Anim.Play("CarryThrow");
        }
    }
}
