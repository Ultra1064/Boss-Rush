using UnityEngine;
namespace Victor
{
    public abstract class State
    {
        protected StateMachine machine;
        public float elapsedTime;

        public State(StateMachine machine)
        {
            this.machine = machine;
        }

        public virtual void OnEnter()
        {

        }

        public virtual void OnUpdate()
        {
            elapsedTime += Time.deltaTime;

            machine.boss.CheckForProjectile(); //Want to be able to reflect from (almost) any state //Maybe disable base.OnUpdate on states that do not need the timer
        }

        public virtual void OnExit()
        {
            
        }
    }
}

