namespace Brackeys9.Entity.Player
{
    public class PlayerGhostState : PlayerState
    {
        public PlayerGhostState(
            EntityStatemachine statemachine,
            PlayerData data,
            PlayerController controller,
            string animationName
        ) : base(statemachine, data, controller, animationName) { }
    }
}
