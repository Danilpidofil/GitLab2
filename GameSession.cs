using System;
using System.Collections.Generic;
using System.Linq;
using GitLab2.Models;

namespace GitLab2.Services
{
    public class GameSession
    {
        private readonly List<EnemyTemplate> templates;
        private readonly Random random = new Random();

        public Player Player { get; } = new Player();
        public Enemy? CurrentEnemy { get; private set; }
        public int Wave { get; private set; } = 0;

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

            CurrentEnemy = new Enemy(chosen, Wave);
        }

        public bool ClickEnemy()
        {
            if (CurrentEnemy == null) return false;

            bool killed = CurrentEnemy.TakeDamage(Player.Damage);
            if (killed)
            {
                Player.AddGold(CurrentEnemy.GoldReward);
                Wave++;
                SpawnNext();
            }
            return killed;
        }
    }
}