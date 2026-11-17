using GitLab2.Models;
using GitLab2.Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace GitLab2.Services
{
    public class GameSession
    {
        private readonly List<EnemyTemplate> templates;
        private readonly Random random = new Random();

        public Player Player { get; } = new Player();
        public Enemy CurrentEnemy { get; private set; }

        public GameSession(EnemyTemplateList templateList)
        {
            templates = templateList.Enemies.ToList();
            if (templates.Count == 0)
                throw new InvalidOperationException("Нет шаблонов противников для игры.");

            NormalizeChances();
            SpawnNext();
        }

        private void NormalizeChances()
        {
            double total = templates.Sum(t => t.SpawnChance);
            if (total <= 0)
            {
                // если все нули — поровну
                double eq = 1.0 / templates.Count;
                foreach (var t in templates) t.SpawnChance = eq;
            }
            else
            {
                foreach (var t in templates) t.SpawnChance /= total;
            }
        }

        public void SpawnNext()
        {
            double roll = random.NextDouble();
            double cumulative = 0;
            EnemyTemplate chosen = templates[templates.Count - 1];

            foreach (var t in templates)
            {
                cumulative += t.SpawnChance;
                if (roll <= cumulative)
                {
                    chosen = t;
                    break;
                }
            }

            CurrentEnemy = new Enemy(chosen);
        }

        public bool ClickEnemy()
        {
            bool killed = CurrentEnemy.TakeDamage(Player.Damage);
            if (killed)
            {
                Player.AddGold(CurrentEnemy.GoldReward);
                SpawnNext();
            }
            return killed;
        }
    }
}