using System.Collections;
using UnityEngine;

namespace Victor
{
    public class ReadyReflectState : State
    {
        int reflectCounter;
        int maxReflects;
        
        public ReadyReflectState(StateMachine machine, int maxReflects) : base(machine)
        {
            reflectCounter = 0;
            this.maxReflects = maxReflects;
        }

        public override void OnEnter()
        {
            base.OnEnter();
        }

        public override void OnUpdate()
        {
            if (machine.boss.playerShot != null && !machine.boss.hasReflected)
            {
                float distanceToPlayer = Vector3.Distance(machine.boss.transform.position, machine.boss.playerShot.transform.position);
                if (distanceToPlayer <= machine.boss.reflectRange && reflectCounter <= maxReflects)
                {
                    machine.boss.hasReflected = true;
                    machine.boss.MeleeAttack();
                    reflectCounter++;
                    if (machine.boss.playerShot.GetComponent<PlayerHomingProjectile>())
                    {
                        machine.boss.playerShot.GetComponent<Reflector>().Reflect();
                        //Debug.Log("If");
                    }
                    else
                    {
                        machine.boss.GetComponentInChildren<Reflector>().Reflect();
                        //Debug.Log("Else");
                    }
                        
                    machine.boss.RunCoroutine();
                    
                    bool? check = machine.boss.CheckForProjectile();
                    if (check != null)
                    {
                        if ((bool)!check)
                        {

                        }
                    }
                }
            }
        }

        public override void OnExit()
        {
            base.OnExit();
        }
    }
}