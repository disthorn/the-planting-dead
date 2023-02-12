namespace Brackeys9.Entity.Player
{
    public class PlayerAbilityState : PlayerState
    {
        public bool isAbilityDone;

        public PlayerAbilityState(
            EntityStatemachine statemachine,
            PlayerData data,
            PlayerController controller,
            string animationName
        ) : base(statemachine, data, controller, animationName) { }

        public override void Enter()
        {
            base.Enter();

            isAbilityDone = false;
        }
    }
}
