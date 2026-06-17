using System.Collections;
using UnityEngine;

namespace VoxelCraft
{
    public enum MonsterStateType
    {
        Idle,
        Chase,
        Attack,
        Die
    }

    public abstract class Monster : MonoBehaviour, IMonsterAI
    {
        [Header("Stats")]
        public float health = 20f;
        public float moveSpeed = 3f;
        public float attackDamage = 3f;
        public float attackCooldown = 1.5f;
        public float followRange = 20f;
        public float attackRange = 2f;

        protected Transform player;
        protected IMonsterState currentState;
        protected MonsterStateType currentStateType;
        protected float lastAttackTime;
        protected bool isDead = false;

        [Header("Drops")]
        public ItemData[] dropItems;
        public int[] dropCounts;

        protected Animator animator;
        protected CharacterController controller;

        protected virtual void Start()
        {
            player = GameManager.Instance.playerTransform;
            animator = GetComponent<Animator>();
            controller = GetComponent<CharacterController>();
            if (controller == null)
                controller = gameObject.AddComponent<CharacterController>();

            ChangeState(MonsterStateType.Idle);
        }

        protected virtual void Update()
        {
            if (isDead || player == null) return;
            currentState?.Update(this);
        }

        public void ChangeState(MonsterStateType newState)
        {
            if (currentState != null)
                currentState.Exit(this);

            currentStateType = newState;
            currentState = GetState(newState);
            currentState?.Enter(this);
        }

        protected abstract IMonsterState GetState(MonsterStateType type);

        public virtual void TakeDamage(float damage)
        {
            if (isDead) return;
            health -= damage;
            if (health <= 0)
            {
                health = 0;
                ChangeState(MonsterStateType.Die);
            }
        }

        protected virtual void Die()
        {
            if (isDead) return;
            isDead = true;
            DropLoot();
            StartCoroutine(DeathRoutine());
        }

        private IEnumerator DeathRoutine()
        {
            yield return new WaitForSeconds(1f);
            Destroy(gameObject);
        }

        protected virtual void DropLoot()
        {
            if (dropItems == null) return;
            for (int i = 0; i < dropItems.Length; i++)
            {
                if (dropItems[i] != null)
                {
                    Vector3 dropPos = transform.position + Vector3.up;
                    GameObject go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    go.transform.position = dropPos;
                    go.transform.localScale = Vector3.one * 0.4f;
                    var pickup = go.AddComponent<ItemPickup>();
                    pickup.Initialize(dropItems[i], dropCounts.Length > i ? dropCounts[i] : 1);
                }
            }
        }

        public abstract void ExecuteBehavior();

        public void ExecuteBehavior()
        {
            currentState?.Update(this);
        }

        public MonsterStateType CurrentState => currentStateType;
        public bool IsDead => isDead;
    }

    public class IdleState : IMonsterState
    {
        private float idleTimer;

        public void Enter(Monster monster)
        {
            idleTimer = Random.Range(2f, 5f);
        }

        public void Update(Monster monster)
        {
            if (monster.player == null) return;
            float dist = Vector3.Distance(monster.transform.position, monster.player.position);
            if (dist <= monster.followRange)
            {
                monster.ChangeState(MonsterStateType.Chase);
                return;
            }
            idleTimer -= Time.deltaTime;
            if (idleTimer <= 0)
                monster.ChangeState(MonsterStateType.Idle);
        }

        public void Exit(Monster monster) { }
    }

    public class ChaseState : IMonsterState
    {
        public void Enter(Monster monster) { }

        public void Update(Monster monster)
        {
            if (monster.player == null) return;
            float dist = Vector3.Distance(monster.transform.position, monster.player.position);

            if (dist > monster.followRange * 1.5f)
            {
                monster.ChangeState(MonsterStateType.Idle);
                return;
            }

            if (dist <= monster.attackRange)
            {
                monster.ChangeState(MonsterStateType.Attack);
                return;
            }

            Vector3 dir = (monster.player.position - monster.transform.position).normalized;
            dir.y = 0;
            monster.transform.rotation = Quaternion.LookRotation(dir);
            monster.controller.Move(dir * monster.moveSpeed * Time.deltaTime);
        }

        public void Exit(Monster monster) { }
    }

    public class AttackState : IMonsterState
    {
        public void Enter(Monster monster) { }

        public void Update(Monster monster)
        {
            if (monster.player == null) return;
            float dist = Vector3.Distance(monster.transform.position, monster.player.position);

            if (dist > monster.attackRange * 1.5f)
            {
                monster.ChangeState(MonsterStateType.Chase);
                return;
            }

            if (Time.time - monster.lastAttackTime >= monster.attackCooldown)
            {
                monster.lastAttackTime = Time.time;
                monster.PerformAttack();
            }
        }

        public void Exit(Monster monster) { }
    }

    public class DieState : IMonsterState
    {
        public void Enter(Monster monster)
        {
            monster.Die();
        }

        public void Update(Monster monster) { }

        public void Exit(Monster monster) { }
    }
}
