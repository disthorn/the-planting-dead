namespace Brackeys9.Entity.Player
{
    public class PlayerIdleState : PlayerGroundedState
    {
        public PlayerIdleState(
            EntityStatemachine statemachine,
            PlayerData data,
            PlayerController controller,
            string animationName
        ) : base(statemachine, data, controller, animationName) { }
        
        
    }
}
