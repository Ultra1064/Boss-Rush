using System.Collections;
using TMPro;
using UnityEngine;

namespace Victor
{
    public class ReadyReflectState : State
    {
        int reflectCounter;
        int maxReflects;
        Transform myShot;
        float distanceToMyShot;
        float distanceToPlayer;
        
        public ReadyReflectState(StateMachine machine, int maxReflects) : base(machine)
        {
            reflectCounter = 0;
            this.maxReflects = maxReflects * machine.boss.phaseNumber;
        }

        public override void OnEnter()
        {
            base.OnEnter();
            machine.boss.Stop();
        }

        public override void OnUpdate()
        {
            machine.boss.FaceTarget(machine.boss.player);
            base.OnUpdate();
            distanceToPlayer = Vector3.Distance(machine.boss.transform.position, machine.boss.player.position);
            if (myShot != null)
            {
                distanceToMyShot = Vector3.Distance(machine.boss.transform.position, myShot.position);
            }
            if (machine.boss.playerShot != null && !machine.boss.hasReflected)
            {
                float distanceToProjectile = Vector3.Distance(machine.boss.transform.position, machine.boss.playerShot.transform.position);
                
                if (distanceToProjectile <= machine.boss.reflectRange) //If player's projectile is in range.
                {
                    if (reflectCounter <= maxReflects) //If I can still reflect
                    {
                        machine.boss.hasReflected = true;
                        machine.boss.MeleeAttack();
                        reflectCounter++;
                        if (machine.boss.playerShot.GetComponent<PlayerHomingProjectile>()) //If it's a reflected projectile
                        {
                            machine.boss.playerShot.GetComponent<Reflector>().Reflect();
                        }
                        else //If it's the regular projectile
                        {
                            machine.boss.GetComponentInChildren<Reflector>().Reflect();
                        }
                        myShot = machine.boss.GrabMyShot();
                        machine.boss.WaitTenthSecond(); //This turns the has reflected bool back off
                    }
                    else //No more reflects!
                    {
                        machine.ChangeState(new StunnedState(machine));
                    }
                }
                else if (Vector3.Dot(machine.boss.DirectionToTarget(machine.boss.player), machine.boss.DirectionToTarget(machine.boss.playerShot.transform)) < 0)
                {
                    machine.ChangeState(new PursuitState(machine));
                }
                machine.boss.playerShot = null; //Must reset playerShot
            }
            else
            {
                if (elapsedTime > 5f)
                    machine.ChangeState(new PursuitState(machine));
            }
        }

        public override void OnExit()
        {
            base.OnExit();
        }
    }
}