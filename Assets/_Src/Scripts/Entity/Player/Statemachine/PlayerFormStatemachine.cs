using Brackeys9.Entity.Player.Input;

namespace Brackeys9.Entity.Player
{
    public class PlayerFormStatemachine : EntityStatemachine
    {
        private PlayerController _controller;
        private PlayerCollision _collision;
        private PlayerInputHandler _input;

        public void Initialize(
            PlayerController controller,
            PlayerCollision collision,
            PlayerInputHandler input
        )
        {
            _controller = controller;
            _collision = collision;
            _input = input;
        }
    }
}
