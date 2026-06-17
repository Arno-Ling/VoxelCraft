using UnityEngine;

namespace VoxelCraft
{
    public class PlayerStatus : Singleton<PlayerStatus>
    {
        private float health;
        private float hunger;
        private float hungerTimer;

        private ConfigData config;
        private float starvationTimer;
        private float regenTimer;

        public float Health => health;
        public float Hunger => hunger;
        public float MaxHealth => config != null ? config.maxHealth : 20f;
        public float MaxHunger => config != null ? config.maxHunger : 20f;

        protected override void Awake()
        {
            base.Awake();
            config = GameManager.Instance.configData;
            health = config.maxHealth;
            hunger = config.maxHunger;
        }

        void Update()
        {
            hungerTimer += Time.deltaTime;
            float drainInterval = config.hungerDrainInterval;

            PlayerController pc = GetComponent<PlayerController>();
            if (pc != null && pc.IsSprinting)
                drainInterval /= config.hungerDrainSprintMultiplier;

            if (hungerTimer >= drainInterval)
            {
                hungerTimer = 0f;
                hunger = Mathf.Max(0, hunger - 1f);
                EventBus.Publish(GameEvent.OnHungerChanged);
            }

            if (hunger <= 0)
            {
                starvationTimer += Time.deltaTime;
                if (starvationTimer >= config.starvationInterval)
                {
                    starvationTimer = 0f;
                    TakeDamage(config.starvationDamage);
                }
            }
            else if (hunger >= config.naturalRegenHungerThreshold && health < config.maxHealth)
            {
                regenTimer += Time.deltaTime;
                if (regenTimer >= config.naturalRegenInterval)
                {
                    regenTimer = 0f;
                    health = Mathf.Min(config.maxHealth, health + config.naturalRegenAmount);
                    EventBus.Publish(GameEvent.OnHealthChanged);
                }
            }
        }

        public void OnJump()
        {
            hunger = Mathf.Max(0, hunger - config.hungerJumpCost);
            EventBus.Publish(GameEvent.OnHungerChanged);
        }

        public void TakeDamage(float amount)
        {
            health = Mathf.Max(0, health - amount);
            EventBus.Publish(GameEvent.OnHealthChanged);
            if (health <= 0)
            {
                EventBus.Publish(GameEvent.OnPlayerDeath);
                Die();
            }
        }

        public void Heal(float amount)
        {
            health = Mathf.Min(config.maxHealth, health + amount);
            EventBus.Publish(GameEvent.OnHealthChanged);
        }

        public void Eat(float hungerRestore)
        {
            hunger = Mathf.Min(config.maxHunger, hunger + hungerRestore);
            hungerTimer = 0f;
            EventBus.Publish(GameEvent.OnHungerChanged);
        }

        private void Die()
        {
            health = config.maxHealth;
            hunger = config.maxHunger;
            transform.position = Vector3.zero;
            EventBus.Publish(GameEvent.OnHealthChanged);
            EventBus.Publish(GameEvent.OnHungerChanged);
            Debug.Log("[PlayerStatus] Player died and respawned.");
        }
    }
}
