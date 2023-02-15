using UnityEngine;

namespace Brackeys9.Entity.Player
{
    public class PlayerRobotState : PlayerState
    {
        public bool IsNextToPlant { get; private set; }
        public Vector2 PlantPos { get; private set; }
        public Transform Plant { get; private set; }

        public PlayerRobotState(
            EntityStatemachine statemachine,
            PlayerData data,
            PlayerController controller
        ) : base(statemachine, data, controller) { }

        public override void Enter()
        {
            base.Enter();

            _controller.Anim.runtimeAnimatorController = _controller.RobotAnim;
            _controller.SetVelocityZero();
        }

        public override void LogicUpdate()
        {
            base.LogicUpdate();

            IsNextToPlant =
                _controller.Coll.PlantRaycastHit()
                && _controller.Coll.PlantRaycastHit().collider.CompareTag("Vegetable");

            if (!IsNextToPlant)
            {
                if (Plant == null)
                {
                    return;
                }
                else
                {
                    Plant.GetComponent<SpriteRenderer>().sprite = Plant
                        .GetComponent<Vegetable>()
                        .sprite;

                    NullPlant();
                }
                return;
            }

            Plant = _controller.Coll.PlantRaycastHit().transform;

            PlantPos = Plant.position;

            Plant.GetComponent<SpriteRenderer>().sprite = Plant
                .GetComponent<Vegetable>()
                .highlightSprite;
        }

        public void NullPlant()
        {
            Plant = null;
        }
    }
}
