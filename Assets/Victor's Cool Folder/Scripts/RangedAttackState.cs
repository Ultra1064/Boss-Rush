using UnityEngine;

namespace Victor
{
    public class RangedAttackState : State
    {
        public RangedAttackState(StateMachine machine) : base(machine)
        {

        }

        public override void OnEnter()
        {
            base.OnEnter();
            machine.boss.FaceTarget(machine.boss.player);
            machine.boss.Stop();
            machine.boss.Shoot();
        }

        public override void OnUpdate()
        {
            base.OnUpdate();
            if (elapsedTime > 10)
            {
                machine.ChangeState(new PursuitState(machine));
            }
        }

        public override void OnExit()
        {
            base.OnExit();
        }
    }
}

