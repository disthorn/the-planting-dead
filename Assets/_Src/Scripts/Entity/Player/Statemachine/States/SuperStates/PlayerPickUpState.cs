using UnityEngine;

namespace Brackeys9.Entity.Player
{
    public class PlayerPickUpState : PlayerState
    {
        public PlayerPickUpState(
            EntityStatemachine statemachine,
            PlayerData data,
            PlayerController controller
        ) : base(statemachine, data, controller) { }

        public override void Enter()
        {
            base.Enter();

            _controller.isTransitioning = true;

            var sprite = _controller.plant.GetComponent<SpriteRenderer>();
            sprite.enabled = false;

            _controller.plant.GetComponent<Rigidbody2D>().bodyType = RigidbodyType2D.Static;

            _controller.Anim.Play("RobotPickup");
        }
    }
}
