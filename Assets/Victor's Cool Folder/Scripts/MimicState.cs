using UnityEngine;
namespace Victor
{
    public class MimicState : State
    {
        PlayerInputActions copiedInput;
        float stayingStillTimer = 0;

        public MimicState(StateMachine machine) : base(machine)
        {

        }

        public override void OnEnter()
        {
            base.OnEnter();
            copiedInput = StaticInputManager.input;
        }

        public override void OnUpdate()
        {
            base.OnUpdate();
            Vector2 moveInput = copiedInput.Player.Move.ReadValue<Vector2>().normalized;
            //Debug.Log(moveInput);
            Vector3 adjustedInput = GetCameraRelativeInput(moveInput);
            machine.boss.targetVelocity = new Vector3(adjustedInput.x * machine.boss.speed, 0, adjustedInput.z * machine.boss.speed);
            if (machine.boss.targetVelocity.magnitude < 0.2f) //If the player isn't moving
            {
                stayingStillTimer += Time.deltaTime;
            }
            else
            {
                stayingStillTimer = 0;
            }
            if (machine.boss.struck)
            {
                machine.boss.Retreat(); //This starts Ranged Attack State
                return;
            }
            if (elapsedTime > 5f / machine.boss.phaseNumber || stayingStillTimer > 2f) //If mimicking is going on too long or player stays still too long, punish
            {
                machine.ChangeState(new PunishState(machine));
                return;
            }
        }

        public override void OnExit()
        {
            base.OnExit();
        }

        Vector3 GetCameraRelativeInput(Vector2 input)
        {
            Transform cam = Camera.main.transform;

            Vector3 camRight = cam.right;
            camRight.y = 0;
            camRight.Normalize();
            Vector3 camForward = cam.forward;
            camForward.y = 0;
            camForward.Normalize();

            return input.x * camRight + input.y * camForward;
        }
    }
}
