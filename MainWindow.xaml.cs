using System;
using System.IO;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media.Imaging;
using GitLab2.Models;
using GitLab2.Services;
using Microsoft.Win32;

namespace GitLab2
{
    public partial class MainWindow : Window
    {
        private GameSession? session;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += MainWindow_Loaded;
        }

        private void MainWindow_Loaded(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Filter = "JSON (*.json)|*.json",
                Title = "Выберите enemies.json"
            };

            if (dlg.ShowDialog() != true)
            {
                Close();
                return;
            }

            var list = new EnemyTemplateList();
            try
            {
                list.LoadFromJson(dlg.FileName);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка чтения JSON: " + ex.Message);
                Close();
                return;
            }

            if (list.Enemies.Count == 0)
            {
                MessageBox.Show("В файле нет шаблонов противников.");
                Close();
                return;
            }

            session = new GameSession(list);
            UpdateUI();
        }

        private void UpdateUI()
        {
            if (session == null || session.CurrentEnemy == null) return;

            var enemy = session.CurrentEnemy;
            var player = session.Player;

            txtEnemyName.Text = enemy.Name;
            txtEnemyHealth.Text = enemy.CurrentHealth.ToString();
            txtEnemyGold.Text = enemy.GoldReward.ToString();

            txtPlayerGold.Text = player.Gold.ToString();
            txtPlayerDamage.Text = player.Damage.ToString();
            txtUpgradeLevel.Text = player.UpgradeLevel.ToString();
            txtUpgradeCost.Text = player.UpgradeCost.ToString();
            txtGoldBonus.Text = $"x{player.GoldBonusMultiplier:0.00}";

            txtWave.Text = session.Wave.ToString();

            LoadEnemyIcon(enemy.IconFullPath);
        }

        private void LoadEnemyIcon(string path)
        {
            imgEnemy.Source = null;
            if (string.IsNullOrEmpty(path) || !File.Exists(path)) return;

            try
            {
                var bmp = new BitmapImage();
                bmp.BeginInit();
                bmp.CacheOption = BitmapCacheOption.OnLoad;
                bmp.UriSource = new Uri(path);
                bmp.EndInit();
                bmp.Freeze();
                imgEnemy.Source = bmp;
            }
            catch { }
        }

        private void ImgEnemy_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (session == null) return;
            session.ClickEnemy();
            UpdateUI();
        }

        private void BtnUpgrade_Click(object sender, RoutedEventArgs e)
        {
            if (session == null) return;
            if (!session.Player.TryUpgrade())
                MessageBox.Show("Недостаточно золота.");
            UpdateUI();
        }
    }
}