namespace Brackeys9.Entity.Player
{
    public class PlayerJumpState : PlayerAbilityState
    {
        public PlayerJumpState(
            EntityStatemachine statemachine,
            PlayerData data,
            PlayerController controller
        ) : base(statemachine, data, controller) { }

        public override void Enter()
        {
            base.Enter();

            _controller.Audio.OnJump();

            _controller.ParticleSystem.Play();

            _controller.SetVelocityY(_data.maxJumpVelocity);

            isAbilityDone = true;
        }
    }
}
