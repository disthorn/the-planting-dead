namespace Brackeys9.Entity.Player
{
    public class PlayerState : EntityState
    {
        protected PlayerController _controller;
        protected PlayerData _data;

        protected PlayerState(
            EntityStatemachine statemachine,
            PlayerData data,
            PlayerController controller
        )
        {
            _statemachine = statemachine;
            _data = data;
            _controller = controller;
        }

        public override void LogicUpdate()
        {
            base.LogicUpdate();

            if (!_controller.canMove)
                return;
        }
    }
}
