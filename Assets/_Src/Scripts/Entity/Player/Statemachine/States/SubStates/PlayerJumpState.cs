namespace Brackeys9.Entity.Player
{
    public class PlayerJumpState : PlayerAbilityState
    {
        public PlayerJumpState(
            EntityStatemachine statemachine,
            PlayerData data,
            PlayerController controller,
            string animationName
        ) : base(statemachine, data, controller, animationName) { }

        public override void Enter()
        {
            base.Enter();

            _controller.Input.SetJumpInputFalse();

            _controller.SetVelocityY(_data.maxJumpVelocity);

            isAbilityDone = true;
        }
    }
}
