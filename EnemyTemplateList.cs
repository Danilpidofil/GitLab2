using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using GitLab2.Models;
using Newtonsoft.Json;

namespace GitLab2.Services
{
    public class EnemyTemplateList
    {
        private readonly List<EnemyTemplate> enemies = new List<EnemyTemplate>();

        public IReadOnlyList<EnemyTemplate> Enemies => enemies;

        public void LoadFromJson(string path)
        {
            if (!File.Exists(path))
                throw new FileNotFoundException("Файл не найден", path);

            var json = File.ReadAllText(path);
            var settings = new JsonSerializerSettings { Culture = CultureInfo.InvariantCulture };
            var loaded = JsonConvert.DeserializeObject<List<EnemyTemplate>>(json, settings);
            if (loaded == null) return;

            enemies.Clear();
            enemies.AddRange(loaded);
        }
    }
}