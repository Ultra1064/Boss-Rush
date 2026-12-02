using UnityEngine;
namespace Victor
{
    public class MoveToCornerState : State
    {
        float greatestDistance;
        Transform corner;
        public MoveToCornerState(StateMachine machine) : base(machine)
        {

        }

        public override void OnEnter()
        {
            base.OnEnter();
            foreach (Transform corner in machine.boss.mapCorners)
            {
                float distance = Vector3.Distance(machine.boss.player.position, corner.position);
                if (distance > greatestDistance)
                {
                    greatestDistance = distance;
                    this.corner = corner;
                }
            }
        }

        public override void OnUpdate()
        {
            base.OnUpdate();
            if (Vector3.Distance(machine.boss.transform.position, corner.position) > 0.25f)
            {
                machine.boss.UpdatePursue(corner);
                if (elapsedTime > 0.5f) // rebuild path every half second
                {
                    elapsedTime = 0;
                    machine.boss.pathNodeIndex = 1;
                    machine.boss.AttemptMakePathToTarget(corner);
                }
            }
            else
            {
                machine.ChangeState(new RangedAttackState(machine));
            }
        }

        public override void OnExit()
        {

        }
    }
}
