using UnityEngine;

namespace VoxelCraft
{
    public class Slime : Monster
    {
        private float jumpTimer;
        private float jumpInterval = 2f;

        protected override void Start()
        {
            health = 5f;
            moveSpeed = 2f;
            attackDamage = 0f;
            attackCooldown = 0f;
            followRange = 0f;
            attackRange = 0f;
            dropItems = new ItemData[] { /* SlimeBall */ };
            dropCounts = new int[] { 1 };
            base.Start();
        }

        protected override IMonsterState GetState(MonsterStateType type)
        {
            switch (type)
            {
                case MonsterStateType.Idle: return new SlimeIdleState();
                case MonsterStateType.Die: return new DieState();
                default: return new SlimeIdleState();
            }
        }

        public class SlimeIdleState : IMonsterState
        {
            private float timer;

            public void Enter(Monster monster)
            {
                timer = Random.Range(1f, 3f);
            }

            public void Update(Monster monster)
            {
                timer -= Time.deltaTime;
                if (timer <= 0)
                {
                    Vector3 randomDir = new Vector3(Random.Range(-1f, 1f), 0, Random.Range(-1f, 1f)).normalized;
                    ((Slime)monster).Jump(randomDir);
                    timer = Random.Range(1f, 3f);
                }
            }

            public void Exit(Monster monster) { }
        }

        private void Jump(Vector3 direction)
        {
            if (controller != null)
                controller.Move(direction * moveSpeed * 0.5f);
        }

        public override void ExecuteBehavior() { }
    }
}
