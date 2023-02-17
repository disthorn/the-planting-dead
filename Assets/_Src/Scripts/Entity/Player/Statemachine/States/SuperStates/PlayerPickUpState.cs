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

            _controller.plant.GetComponent<BoxCollider2D>().enabled = false;
            _controller.plant.GetComponent<Vegetable>().doPhysics = false;

            _controller.Anim.Play("RobotPickup");
        }
    }
}
