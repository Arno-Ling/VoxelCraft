using UnityEngine;

namespace VoxelCraft
{
    public class Skeleton : Monster
    {
        public GameObject arrowPrefab;
        public float shootForce = 20f;

        protected override void Start()
        {
            health = 15f;
            moveSpeed = 3f;
            attackDamage = 4f;
            attackCooldown = 2f;
            followRange = 25f;
            attackRange = 15f;
            dropItems = new ItemData[] { /* Bone, Arrow */ };
            dropCounts = new int[] { 1, 3 };
            base.Start();
        }

        protected override IMonsterState GetState(MonsterStateType type)
        {
            switch (type)
            {
                case MonsterStateType.Idle: return new IdleState();
                case MonsterStateType.Chase: return new ChaseState();
                case MonsterStateType.Attack: return new SkeletonAttackState();
                case MonsterStateType.Die: return new DieState();
                default: return new IdleState();
            }
        }

        public void ShootArrow()
        {
            if (player == null) return;
            Vector3 dir = (player.position - transform.position).normalized;
            dir.y += 0.2f;

            GameObject arrow = Instantiate(arrowPrefab, transform.position + Vector3.up * 1.5f, Quaternion.LookRotation(dir));
            Rigidbody rb = arrow.GetComponent<Rigidbody>();
            if (rb == null) rb = arrow.AddComponent<Rigidbody>();
            rb.AddForce(dir * shootForce, ForceMode.Impulse);
            Destroy(arrow, 5f);
        }
    }

    public class SkeletonAttackState : IMonsterState
    {
        public void Enter(Monster monster) { }

        public void Update(Monster monster)
        {
            if (monster.player == null) return;
            float dist = Vector3.Distance(monster.transform.position, monster.player.position);

            if (dist > ((Skeleton)monster).attackRange * 1.5f)
            {
                monster.ChangeState(MonsterStateType.Chase);
                return;
            }

            Vector3 dir = (monster.player.position - monster.transform.position).normalized;
            dir.y = 0;
            monster.transform.rotation = Quaternion.LookRotation(dir);

            if (Time.time - monster.lastAttackTime >= monster.attackCooldown)
            {
                monster.lastAttackTime = Time.time;
                ((Skeleton)monster).ShootArrow();
            }
        }

        public void Exit(Monster monster) { }
    }
}
