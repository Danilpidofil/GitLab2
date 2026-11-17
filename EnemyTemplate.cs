namespace GitLab2.Models
{
    public class EnemyTemplate
    {
        public string Name { get; set; } = "Новый противник";
        public int BaseHealth { get; set; } = 100;
        public double HealthModifier { get; set; } = 1.0;
        public int BaseGold { get; set; } = 10;
        public double GoldModifier { get; set; } = 1.0;
        public double SpawnChance { get; set; } = 0.5;
        public string IconFileName { get; set; } = string.Empty;
        public string IconFullPath { get; set; } = string.Empty;

        public EnemyIcon GetIcon() =>
            new EnemyIcon { FileName = IconFileName, FullPath = IconFullPath };

        public void SetIcon(EnemyIcon icon)
        {
            IconFileName = icon?.FileName ?? string.Empty;
            IconFullPath = icon?.FullPath ?? string.Empty;
        }

        public override string ToString() => Name;
    }
}