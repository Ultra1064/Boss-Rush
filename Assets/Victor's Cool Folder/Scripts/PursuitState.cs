using UnityEngine;

namespace Victor
{
    public class PursuitState : State
    {
        Transform closestCorner;
        public PursuitState(StateMachine machine) : base(machine)
        {

        }

        public override void OnEnter()
        {
            base.OnEnter();
        }

        public override void OnUpdate()
        {
            base.OnUpdate();

            machine.boss.UpdatePursue(machine.boss.player);

            if (machine.boss.inMeleeRange)
            {
                // do melee attack
                machine.ChangeState(new MeleeState(machine));
                return;
            }

            if (machine.boss.inMimicRange)
            {
                machine.ChangeState(new MimicState(machine));
                return;
            }

            if (elapsedTime > 0.5f) // rebuild path every half second
            {
                elapsedTime = 0;
                machine.boss.pathNodeIndex = 1;
                machine.boss.AttemptMakePathToTarget(machine.boss.player);
            }
        }

        public override void OnExit()
        {
            base.OnExit();
            machine.boss.Stop();
        }
    }
}
