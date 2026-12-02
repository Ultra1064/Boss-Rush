using UnityEngine;
namespace Victor
{
    public class PunishState : State
    {
        public PunishState(StateMachine machine) : base(machine)
        {

        }

        public override void OnEnter()
        {
            base.OnEnter();
            machine.boss.Punish(); //Need to exit through the coroutine
        }

        public override void OnUpdate()
        {

        }

        public override void OnExit()
        {

        }
    }
}
