namespace Brackeys9.Entity.Player
{
    public class PlayerState : EntityState
    {
        protected PlayerController _controller;
        protected PlayerData _data;

        public PlayerState(
            EntityStatemachine statemachine,
            PlayerData data,
            PlayerController controller,
            string animationName
        )
        {
            _statemachine = statemachine;
            _data = data;
            _controller = controller;
            _animationName = animationName;
        }
    }
}
