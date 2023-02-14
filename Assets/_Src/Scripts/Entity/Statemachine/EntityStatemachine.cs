using UnityEngine;

namespace Brackeys9.Entity
{
    public class EntityStatemachine
    {
        public EntityState State { get; private set; }

        public void Initialize(EntityState startingState)
        {
            State = startingState;
            State.Enter();
        }

        public void ChangeState(EntityState newState)
        {
            State.Exit();
            State = newState;
            State.Enter();
        }

        public virtual void TransitionBetweenStates() { }
    }
}
