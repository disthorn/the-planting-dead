namespace Brackeys9.Entity.Player
{
    public class PlayerCarryState : PlayerState
    {
        public PlayerCarryState(
            EntityStatemachine statemachine,
            PlayerData data,
            PlayerController controller,
            string animationName
        ) : base(statemachine, data, controller, animationName) { }
    }
}
