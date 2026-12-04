using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Victor
{
    public class VictorBoss : MonoBehaviour
    {
        public float speed;
        [SerializeField] GameObject meleeWeapon;

        Navigator navigator;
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

        //Mimic Range
        public bool inMimicRange = false;

        //Mimic Counter //The boss can mimic X times before doing a ranged attack
        public int mimicMax = 3;
        public int mimicCounter = 0;

        //Struck bool for mimic state
        public bool struck = false;

        //Map Corners Array
        public Transform[] mapCorners;

        //My Bullet That I Shoot
        public GameObject bossShot;

        //Phases!
        public int phaseNumber = 1;
        bool phase2Reached = false;
        bool phase3Reached = false;

        //Wackiest way to ever obtain my health value (or at least percentage)
        [SerializeField] Image healthBar;
        float healthPercentage => healthBar.fillAmount * 100; //The health in the Damageable script is private, but, I found my way in.

        private void Awake()
        {
            machine = new StateMachine(this); //No components needed
            
            navigator = GetComponent<Navigator>();
            player = FindFirstObjectByType<PlayerLogic>().transform;
            rb = GetComponent<Rigidbody>();
            phaseNumber = 1;
        }

        private void Start()
        {
            machine.ChangeState(new IdleState(machine)); //This starts the states!
            transform.position = new Vector3(transform.position.x, 72.64625f, transform.position.z); //For some reason the boss starts halfway in the ground, not even this line fixes it.
        }

        void Update()
        {
            machine.OnUpdate();
            //Debug.Log(machine.currentState.GetType().Name); //This beautiful line of code gets the name of the state's class at runtime.
            if (!phase2Reached && healthPercentage <= 50)
            {
                phase2Reached = true;
                phaseNumber++;
            }
            if (!phase3Reached && healthPercentage <= 20)
            {
                phase3Reached = true;
                phaseNumber++;
            }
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
            Stop();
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
                    machine.ChangeState(new ReadyReflectState(machine, 2 * phaseNumber));
                return true;
            }
            return false;
        }

        public Transform GrabMyShot()
        {
            return FindAnyObjectByType<BossHomingProjectile>().transform;
        }

        public void WaitTenthSecond() //Just in case the boss reflects multiple times on accident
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

            if (AttemptMakePathToTarget(player))
            {
                pathNodeIndex = 0;

                return true;
            }

            Debug.Log("failed attempt to pursue");

            return false;
        }

        public void UpdatePursue(Transform target)
        {
            //Debug.Log("in pursue");
            if (!(pathNodeIndex >= navigator.PathNodes.Count))
                currentTargetNodePosition = navigator.PathNodes[pathNodeIndex];
            else
                pathNodeIndex = 0;

                //Debug.Log("current target position is " + currentTargetNodePosition + " at index " + pathNodeIndex);

                Vector3 dirToNode = (currentTargetNodePosition - transform.position);//.normalized;
            dirToNode.y = 0;
            dirToNode.Normalize();

            transform.forward = dirToNode;

            float distToNode = Vector3.Distance(currentTargetNodePosition, transform.position);

            //Debug.Log("distance to node: " + distToNode);

            if (distToNode < 3f)
            {
                //Debug.Log("close to node");
                pathNodeIndex++;

                if (pathNodeIndex >= navigator.PathNodes.Count)
                {
                    pathNodeIndex = 0;
                    AttemptMakePathToTarget(target);
                    return;
                }

            }

            targetVelocity = transform.forward * speed;
            targetVelocity.y = rb.linearVelocity.y;
        }

        public void MeleeAttack()
        {
            var dirToPlayer = (player.transform.position - base.transform.position).normalized;
            dirToPlayer.y = 0;
            base.transform.forward = dirToPlayer;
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
            targetVelocity = base.transform.forward * 20;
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
            do //Do this until the boss is in enemy range
            {
                FaceTarget(player);
                yield return StartCoroutine(HandleDash());
                FaceTarget(player); //The inMeleeRange trigger sometimes won't trigger unless this happenss
            }
            while (!inMeleeRange);
            yield return StartCoroutine(HandleMelee());
            FaceAwayFromPlayer();
            yield return StartCoroutine(HandleDash());
            yield return new WaitForSeconds(0.25f);
            machine.ChangeState(new PursuitState(machine));
        }

        public void Death()
        {
            navigator.enabled = false;
            targetVelocity = Vector3.zero;
            GameManager.instance.GoToNextLevel();
            //state = EnemyStates.dead;
        }

        public bool AttemptMakePathToTarget(Transform target)
        {
            return (navigator.CalculatePathToPosition(target.position));
        }

        public Vector3 DirectionToTarget(Transform target)
        {
            return (target.position - transform.position).normalized;
        }

        public void SetInMeleeRange(bool inMeleeRange)
        {
            this.inMeleeRange = inMeleeRange;
        }

        public void SetInMimicRange(bool inMimicRange)
        {
            this.inMimicRange = inMimicRange;
        }

        public void FaceTarget(Transform target)
        {
            base.transform.LookAt(target);
            Stop();
        }

        public void FaceDirection(Vector3 direction)
        {
            base.transform.LookAt(direction);
            Stop();
        }

        public void FaceAwayFromPlayer()
        {
            var direction = (player.position - transform.position).normalized * -1;
            direction.y = 0;
            transform.forward = direction;
        }

        public void Struck()
        {
            StartCoroutine(HandleStruck());
        }

        IEnumerator HandleStruck()
        {
            struck = true;
            yield return new WaitForSeconds(0.1f);
            struck = false;
        }

        public void Retreat()
        {
            StartCoroutine(HandleRetreat());
        }

        IEnumerator HandleRetreat()
        {
            FaceAwayFromPlayer();
            yield return StartCoroutine(HandleDash());
            machine.ChangeState(new MoveToCornerState(machine));
        }

        public void Shoot()
        {
            GameObject shot = Instantiate(bossShot, new Vector3(transform.position.x, transform.position.y, transform.position.z + 1), Quaternion.identity);
            shot.transform.forward = transform.forward;
        }

        public void DashToCorner(Transform corner)
        {
            StartCoroutine(HandleCorner(corner));
        }

        IEnumerator HandleCorner(Transform corner)
        {
            do
            {
                FaceTarget(corner);
                yield return StartCoroutine(HandleDash());
            }
            while (Vector3.Distance(transform.position, corner.position) > 1);
            machine.ChangeState(new RangedAttackState(machine));
        }
    }
}

