namespace Brackeys9.Entity.Player
{
    public class PlayerAbilityState : PlayerState
    {
        public bool isAbilityDone;

        public PlayerAbilityState(
            EntityStatemachine statemachine,
            PlayerData data,
            PlayerController controller
        ) : base(statemachine, data, controller) { }

        public override void Enter()
        {
            base.Enter();

            isAbilityDone = false;
        }
    }
}
