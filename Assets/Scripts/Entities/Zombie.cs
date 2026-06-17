using UnityEngine;

namespace VoxelCraft
{
    public class Zombie : Monster
    {
        protected override void Start()
        {
            health = 20f;
            moveSpeed = 2.5f;
            attackDamage = 3f;
            attackCooldown = 1.5f;
            followRange = 20f;
            attackRange = 2f;
            dropItems = new ItemData[] { /* RottonFlesh */ };
            dropCounts = new int[] { 1 };
            base.Start();
        }

        protected override IMonsterState GetState(MonsterStateType type)
        {
            switch (type)
            {
                case MonsterStateType.Idle: return new IdleState();
                case MonsterStateType.Chase: return new ChaseState();
                case MonsterStateType.Attack: return new AttackState();
                case MonsterStateType.Die: return new DieState();
                default: return new IdleState();
            }
        }

        public void PerformAttack()
        {
            if (player == null) return;
            float dist = Vector3.Distance(transform.position, player.position);
            if (dist <= attackRange)
                PlayerStatus.Instance?.TakeDamage(attackDamage);
        }
    }
}
