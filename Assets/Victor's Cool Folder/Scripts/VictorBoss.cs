using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

namespace Victor
{
    public class VictorBoss : MonoBehaviour
    {
        [SerializeField] float speed;
        [SerializeField] GameObject meleeWeapon;

        Navigator navigator;
        Transform form;
        public Transform player;
        Rigidbody rb;

        StateMachine machine;

        Vector3 currentTargetNodePosition;
        public int pathNodeIndex = 0;
        public Vector3 targetVelocity;
        public bool inMeleeRange = false;

        public ParticleSystem stunEffects;

        public float reflectRange = 2;
        public bool hasReflected = false;

        //Dash Events
        public UnityEvent OnStartDash;
        public UnityEvent OnEndDash;

        //Sounds
        [SerializeField] AudioClip dashSound;

        //Tracked Projectile
        Projectile projectile;
        public GameObject playerShot;

        private void Awake()
        {
            machine = new StateMachine(this); //No components needed
            
            navigator = GetComponent<Navigator>();
            player = FindFirstObjectByType<PlayerLogic>().transform;
            rb = GetComponent<Rigidbody>();
            form = transform;
        }

        private void Start()
        {
            machine.ChangeState(new IdleState(machine)); //This starts the states!
        }

        void Update()
        {
            machine.OnUpdate();
            //Debug.Log(machine.currentState.GetType().Name); //This beautiful line of code gets the name of the state's class at runtime.
        }

        private void FixedUpdate()
        {
            rb.linearVelocity = targetVelocity;
        }

        public void Stop()
        {
            targetVelocity = Vector3.zero;
        }

        public void Stun()
        {
            machine.ChangeState(new StunnedState(machine));
            stunEffects.Play();
        }

        public bool CheckForProjectile()
        {
            Projectile[] projectiles = FindObjectsByType<Projectile>(FindObjectsSortMode.None);
            foreach (Projectile shot in projectiles)
            {
                if (shot.gameObject.layer == 8) //8 is PlayerDamage
                {
                    projectile = shot;
                }
            }
            if (projectile != null)
                playerShot = projectile.gameObject;
            if (playerShot != null)
            {
                if (machine.GetState() is not ReadyReflectState) //Do not change states if already in state
                    machine.ChangeState(new ReadyReflectState(machine, 3));
                return true;
            }
            return false;
        }

        public Transform GrabMyShot()
        {
            return FindAnyObjectByType<BossHomingProjectile>().transform;
        }

        public void RunCoroutine() //Just in case the boss reflects multiple times on accident
        {
            StartCoroutine(WaitSeconds());
        }
        IEnumerator WaitSeconds()
        {
            yield return new WaitForSeconds(0.1f);
            hasReflected = false;
        }

        public bool AttemptBeginPursue()
        {
            //Debug.Log("attempting to pursue");

            if (AttemptMakePathToPlayer())
            {
                pathNodeIndex = 0;

                return true;
            }

            Debug.Log("failed attempt to pursue");

            return false;
        }

        public void UpdatePursue()
        {
            //Debug.Log("in pursue");

            currentTargetNodePosition = navigator.PathNodes[pathNodeIndex];

            //Debug.Log("current target position is " + currentTargetNodePosition + " at index " + pathNodeIndex);

            Vector3 dirToNode = (currentTargetNodePosition - form.position);//.normalized;
            dirToNode.y = 0;
            dirToNode.Normalize();

            form.forward = dirToNode;

            float distToNode = Vector3.Distance(currentTargetNodePosition, form.position);

            //Debug.Log("distance to node: " + distToNode);

            if (distToNode < 3f)
            {
                //Debug.Log("close to node");
                pathNodeIndex++;

                if (pathNodeIndex >= navigator.PathNodes.Count)
                {
                    pathNodeIndex = 0;
                    AttemptMakePathToPlayer();
                    return;
                }

            }

            targetVelocity = form.forward * speed;
            targetVelocity.y = rb.linearVelocity.y;
        }

        public void MeleeAttack()
        {
            var dirToPlayer = (player.transform.position - transform.position).normalized;
            dirToPlayer.y = 0;
            transform.forward = dirToPlayer;
            targetVelocity = Vector3.zero;
            StartCoroutine(HandleMelee());
        }

        IEnumerator HandleMelee()
        {
            //timeSinceLastMelee = 0;
            meleeWeapon.SetActive(true);
            meleeWeapon.GetComponent<Animator>().SetTrigger("swing");
            yield return new WaitForSeconds(0.25f);
            meleeWeapon.SetActive(false);
        }

        public void Dash()
        {
            StartCoroutine(HandleDash());
        }

        IEnumerator HandleDash() //Pulled from PlayerLogic
        {
            OnStartDash?.Invoke();
            SoundEffectsManager.instance.PlayAudioClip(dashSound, true);
            //canControl = false;
            targetVelocity = transform.forward * 20;
            yield return new WaitForSeconds(0.25f);
            Stop();
            //canControl = true;
            OnEndDash?.Invoke();
        }

        public void Punish()
        {
            StartCoroutine(HandlePunish());
        }
        IEnumerator HandlePunish()
        {
            FaceTarget(player);
            yield return StartCoroutine(HandleDash());
            FaceTarget(player);
            yield return StartCoroutine(HandleMelee());
            FaceAwayFromPlayer();
            yield return StartCoroutine(HandleDash());
        }

        public void Death()
        {
            navigator.enabled = false;
            targetVelocity = Vector3.zero;
            GameManager.instance.GoToNextLevel();
            //state = EnemyStates.dead;
        }

        public bool AttemptMakePathToPlayer()
        {
            return (navigator.CalculatePathToPosition(player.position));
        }

        public Vector3 DirectionToTarget(Transform target)
        {
            return (target.position - transform.position).normalized;
        }

        public void SetInMeleeRange(bool inMeleeRange)
        {
            this.inMeleeRange = inMeleeRange;
        }

        public void FaceTarget(Transform target)
        {
            transform.LookAt(target);
            Stop();
        }

        public void FaceDirection(Vector3 direction)
        {
            transform.LookAt(direction);
            Stop();
        }

        public void FaceAwayFromPlayer()
        {
            var direction = (player.position - transform.position).normalized * -1;
            direction.y = 0;
            transform.forward = direction;
        }
    }
}

