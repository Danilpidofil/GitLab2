using GitLab2.Models;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.IO;
using System.Linq;
using System.Xml;

namespace GitLab2.Services
{
    public class EnemyTemplateList
    {
        private readonly ObservableCollection<EnemyTemplate> enemies =
            new ObservableCollection<EnemyTemplate>();

        public ObservableCollection<EnemyTemplate> Observable => enemies;

        public IReadOnlyList<EnemyTemplate> Enemies => enemies;

        public void Add(EnemyTemplate enemy) => enemies.Add(enemy);
        public bool Remove(EnemyTemplate enemy) => enemies.Remove(enemy);
        public void Clear() => enemies.Clear();

        public EnemyTemplate? GetEnemyByIndex(int index) =>
            (index >= 0 && index < enemies.Count) ? enemies[index] : null;

        public EnemyTemplate? GetEnemyByName(string name) =>
            enemies.FirstOrDefault(e => string.Equals(e.Name, name, StringComparison.OrdinalIgnoreCase));

        public void SaveToJson(string path)
        {
            var json = JsonConvert.SerializeObject(enemies, Formatting.Indented);
            File.WriteAllText(path, json);
        }

        public void LoadFromJson(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException("Файл не найден", path);

            var json = File.ReadAllText(path);
            var loaded = JsonConvert.DeserializeObject<List<EnemyTemplate>>(json);
            if (loaded == null) return;

            enemies.Clear();
            foreach (var e in loaded) enemies.Add(e);
        }
    }
}