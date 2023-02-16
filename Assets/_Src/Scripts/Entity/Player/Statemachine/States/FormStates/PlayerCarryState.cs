using UnityEngine;

namespace Brackeys9.Entity.Player
{
    public class PlayerCarryState : PlayerState
    {
        public PlayerCarryState(
            EntityStatemachine statemachine,
            PlayerData data,
            PlayerController controller
        ) : base(statemachine, data, controller) { }

        public override void Enter()
        {
            base.Enter();

            _controller.Coll.bc.offset = new Vector2(0.001019f, -0.12503f);
            _controller.Coll.bc.size = new Vector2(0.999313f, 1.749935f);

            foreach (var item in _controller.itemsToHighlight)
            {
                item.DeHighlight();
            }
            _controller.itemsToHighlight.Clear();

            _controller.plant.GetComponent<SpriteRenderer>().sprite = _controller.plant
                .GetComponent<Vegetable>()
                .sprite;

            _controller.plant.GetComponent<BoxCollider2D>().enabled = false;
            _controller.Anim.runtimeAnimatorController = _controller.CarryAnim;
            _controller.SetVelocityZero();
        }
    }
}
