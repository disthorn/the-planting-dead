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
    }
}
