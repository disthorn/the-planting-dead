using UnityEngine;

namespace Brackeys9.Entity
{
    public abstract class EntityState
    {
        public string stateName;

        public float startTime;

        protected bool _exitingState;

        protected EntityStatemachine _statemachine;

        public virtual void Enter()
        {
            _exitingState = false;
            startTime = Time.time;
        }

        public virtual void Exit()
        {
            _exitingState = true;
        }

        public virtual void LogicUpdate() { }

        public virtual void PhysicsUpdate() { }
    }
}
