using UnityEngine;

namespace Brackeys9.Entity
{
    public abstract class EntityController<T, T2> : EntityController<T>
        where T : EntityStatemachine
        where T2 : EntityStatemachine
    {
        public T2 InteractionStatemachine { get; protected set; }

        protected override void Update()
        {
            base.Update();
            InteractionStatemachine.State.LogicUpdate();

            InteractionStatemachine.TransitionBetweenStates();
        }

        protected override void FixedUpdate()
        {
            base.FixedUpdate();
            InteractionStatemachine.State.PhysicsUpdate();
        }
    }

    public abstract class EntityController<T> : EntityController where T : EntityStatemachine
    {
        public T Statemachine { get; protected set; }

        protected virtual void Update()
        {
            Statemachine.State.LogicUpdate();

            Statemachine.TransitionBetweenStates();
        }

        protected virtual void FixedUpdate()
        {
            Statemachine.State.PhysicsUpdate();
        }
    }

    public abstract class EntityController : MonoBehaviour
    {
        public Vector2 velocity;

        public void SetVelocityZero() => velocity.Set(0f, 0f);

        public void SetVelocityY(float newVelocity) => velocity.Set(velocity.x, newVelocity);

        public void SetVelocityX(float newVelocity) => velocity.Set(newVelocity, velocity.y);

        public void SetVelocity(float newVelocityX, float newVelocityY) =>
            velocity.Set(newVelocityX, newVelocityY);
    }
}
