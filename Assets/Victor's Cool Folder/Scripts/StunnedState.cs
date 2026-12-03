using UnityEngine;
namespace Victor
{
    public class StunnedState : State
    {
        float stunTimer = 0;
        public StunnedState(StateMachine machine) : base(machine)
        {

        }

        public override void OnEnter()
        {
            base.OnEnter();
            machine.boss.Stun();
        }

        public override void OnUpdate()
        {
            stunTimer += Time.deltaTime;

            if (stunTimer > 5.0f)
            {
                machine.ChangeState(new PursuitState(machine)); //C# garbage collects unused states
            }
        }

        public override void OnExit()
        {
            base.OnExit();
        }
    }
}
