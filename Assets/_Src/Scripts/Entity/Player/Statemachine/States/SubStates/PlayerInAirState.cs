namespace Brackeys9.Entity.Player
{
    public class PlayerInAirState : PlayerState
    {
        public PlayerInAirState(
            EntityStatemachine statemachine,
            PlayerData data,
            PlayerController controller,
            string animationName
        ) : base(statemachine, data, controller, animationName) { }

        public override void LogicUpdate()
        {
            base.LogicUpdate();

            _controller.CalculateVelocity(PlayerData.airAcceleration);
        }
    }
}
