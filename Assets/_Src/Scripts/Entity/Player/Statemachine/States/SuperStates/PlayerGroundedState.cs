namespace Brackeys9.Entity.Player
{
    public class PlayerGroundedState : PlayerState
    {
        public PlayerGroundedState(
            EntityStatemachine statemachine,
            PlayerData data,
            PlayerController controller,
            string animationName
        ) : base(statemachine, data, controller, animationName) { }

        public override void LogicUpdate()
        {
            base.LogicUpdate();

            _controller.CalculateVelocity(PlayerData.groundAcceleration);
        }
    }
}
