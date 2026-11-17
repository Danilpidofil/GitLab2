namespace GitLab2.Models
{
    public class Enemy
    {
        public string Name { get; private set; }
        public BigNumber CurrentHealth { get; private set; }
        public BigNumber MaxHealth { get; private set; }
        public BigNumber GoldReward { get; private set; }
        public string IconFullPath { get; private set; }

        public Enemy(EnemyTemplate template, int wave)
        {
            Name = template.Name;
            IconFullPath = template.IconFullPath;

            var healthScale = template.HealthModifier * (1 + 0.1 * wave);
            MaxHealth = new BigNumber(template.BaseHealth.ToString()) * healthScale;
            CurrentHealth = MaxHealth;

            var goldScale = template.GoldModifier * (1 + 0.05 * wave);
            GoldReward = new BigNumber(template.BaseGold.ToString()) * goldScale;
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