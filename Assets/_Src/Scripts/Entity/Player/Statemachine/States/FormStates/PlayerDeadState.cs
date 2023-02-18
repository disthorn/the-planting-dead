namespace Brackeys9.Entity.Player
{
    public class PlayerDeadState : PlayerState
    {
        public PlayerDeadState(
            EntityStatemachine statemachine,
            PlayerData data,
            PlayerController controller
        ) : base(statemachine, data, controller) { }
    }
}
