using GitLab2.Models;

namespace GitLab2.Models
{
    public class Enemy
    {
        public string Name { get; private set; }
        public BigNumber CurrentHealth { get; private set; }
        public BigNumber MaxHealth { get; private set; }
        public BigNumber GoldReward { get; private set; }
        public string IconFullPath { get; private set; }

        public Enemy(EnemyTemplate template)
        {
            Name = template.Name;
            IconFullPath = template.IconFullPath;

            // Масштабирование по модификаторам
            MaxHealth = new BigNumber(template.BaseHealth.ToString())
                        * template.HealthModifier;
            CurrentHealth = MaxHealth;

            GoldReward = new BigNumber(template.BaseGold.ToString())
                         * template.GoldModifier;
        }

        public bool TakeDamage(BigNumber damage)
        {
            CurrentHealth -= damage;
            if (CurrentHealth < new BigNumber("0"))
                CurrentHealth = new BigNumber("0");

            return CurrentHealth == new BigNumber("0");
        }
    }
}