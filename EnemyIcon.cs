using System.IO;

namespace GitLab2.Models
{
    public class EnemyIcon
    {
        public string FileName { get; set; } = string.Empty;
        public string FullPath { get; set; } = string.Empty;

        public EnemyIcon() { }

        public EnemyIcon(string fullPath)
        {
            FullPath = fullPath;
            FileName = Path.GetFileName(fullPath);
        }
    }
}