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
            machine.boss.DashToCorner(corner); //Exits through this function
        }

        public override void OnUpdate()
        {
            
        }

        public override void OnExit()
        {
            machine.boss.Stop();
        }
    }
}
