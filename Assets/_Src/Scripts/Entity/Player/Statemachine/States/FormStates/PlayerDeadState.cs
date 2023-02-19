using UnityEngine;

namespace Brackeys9.Entity.Player
{
    public class PlayerDeadState : PlayerState
    {
        public PlayerDeadState(
            EntityStatemachine statemachine,
            PlayerData data,
            PlayerController controller
        ) : base(statemachine, data, controller) { }

        public override void Enter()
        {
            base.Enter();
            _controller.ui.GetComponent<Canvas>().enabled = true;
        }
    }
}
