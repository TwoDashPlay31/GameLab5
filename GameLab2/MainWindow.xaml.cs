using System.Windows;
using System.Windows.Input;
using System.IO;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace GameLab2
{
    public partial class MainWindow : Window
    {
        private Player _player;

        // Контроллеры логики. Окно с ними общается через события (ЛР5):
        // контроллеры сообщают, ЧТО произошло, а окно решает, КАК это показать.
        private CEnemyController _enemyController;
        private CBonusController _bonusController;

        private DispatcherTimer _timer;
        private const double TickSeconds = 0.05;

        // Прогресс игрока сохраняется через интерфейс ISaveList<Player>
        private readonly GameData.ISaveList<Player> _playerSaver = new PlayerSaver();
        private readonly string progressPath = Path.Combine(AppContext.BaseDirectory, "progress.json");

        string jsonPath = Path.Combine(AppContext.BaseDirectory, "icons", "enemies.json");

        public MainWindow()
        {
            InitializeComponent();

            _player = new Player();
            _enemyController = new CEnemyController();
            _bonusController = new CBonusController(new Size(0, 0));

            // ---------- Подписка на события (все в одном месте — в конструкторе окна) ----------
            _enemyController.enemyChanged += ShowEnemy;        // появление / замена противника
            _enemyController.enemyChanged += LogMessage;
            _enemyController.enemyDamaged += OnEnemyDamaged;   // противник получил урон
            _enemyController.enemyKilled += LogMessage;        // противник побеждён

            _bonusController.addObject += AddSphereToScene;        // сфера появилась
            _bonusController.removeObject += RemoveSphereFromScene; // сфера исчезла
            _bonusController.removeObject += LogMessage;            // второй обработчик того же события

            AddLog("Игра началась!");

            _enemyController.LoadTemplates(jsonPath);
            _enemyController.SpawnNext(_player.DefeatedCount); // вызовет enemyChanged -> ShowEnemy

            _timer = new DispatcherTimer();
            _timer.Interval = TimeSpan.FromSeconds(TickSeconds);
            _timer.Tick += Timer_Tick;
            _timer.Start();
        }

        // ---------- Обработчики событий ----------

        // enemyChanged: показать нового противника
        private void ShowEnemy(object sender, CEnemyEventArgs e)
        {
            EnemyName.Text = e.enemy.Name;
            EnemyType.Text = e.enemy.TypeTitle;
            EnemyHitPoint.Text = e.enemy.CurrentHitPoints.ToString();
            GoldFromenemy.Text = e.enemy.GoldReward.ToString();
            ShowEnemyImage(e.enemy);
            UpdatePlayerUI();
        }

        // enemyDamaged: обновить здоровье противника и записать удар (или лечение) в лог
        private void OnEnemyDamaged(object sender, CEnemyEventArgs e)
        {
            EnemyHitPoint.Text = e.enemy.CurrentHitPoints.ToString();
            AddLog(e.msg);
        }

        // addObject: нарисовать сферу на холсте
        private void AddSphereToScene(object sender, CSceneEventArgs e)
        {
            BonusCanvas.Children.Add(e.sprite);
        }

        // removeObject: убрать сферу с холста
        private void RemoveSphereFromScene(object sender, CSceneEventArgs e)
        {
            BonusCanvas.Children.Remove(e.sprite);
        }

        // Лог: подписан сразу на несколько событий разных контроллеров
        private void LogMessage(object sender, EventArgs e)
        {
            string msg = "";
            if (e is CSceneEventArgs sceneArgs) msg = sceneArgs.msg;
            else if (e is CEnemyEventArgs enemyArgs) msg = enemyArgs.msg;

            if (msg != "")
                AddLog(msg);
        }

        // ---------- Игровой цикл и клики ----------

        // Каждый тик: перезарядка, эффекты, появление/исчезновение сфер
        private void Timer_Tick(object? sender, EventArgs e)
        {
            _player.Update(TickSeconds);
            _bonusController.update(TickSeconds, GoldForSphere());
            UpdateCooldownUI();
            UpdateEffectsUI();
            PlayerDamage.Text = _player.CurrentDamage.ToString(); // урон меняется, когда эффект заканчивается
        }

        // Сколько золота даёт жёлтая сфера — половина награды за текущего врага
        private BigNumber GoldForSphere()
        {
            if (_enemyController.Current == null) return new BigNumber("1");
            return _enemyController.Current.GoldReward / 2.0;
        }

        private void BonusCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            _bonusController.setSceneSize(e.NewSize);
        }

        // Клик по зоне: сначала проверяем сферы, если мимо — атакуем врага
        private void Zone_MouseDown(object sender, MouseButtonEventArgs e)
        {
            Point mousePosition = e.GetPosition(BonusCanvas);

            if (_bonusController.mouseClick(mousePosition, _player))
            {
                UpdatePlayerUI();
                return;
            }

            _enemyController.Attack(_player); // результат придёт через события
            UpdatePlayerUI();
        }

        // ---------- Кнопки ----------

        private void UpgradeClick(object sender, RoutedEventArgs e)
        {
            if (_player.TryUpgrade())
                AddLog($"Урон улучшен, уровень {_player.Lvl}");
            UpdatePlayerUI();
        }

        private void UpgradeCooldownClick(object sender, RoutedEventArgs e)
        {
            if (_player.TryUpgradeCooldown())
                AddLog($"Перезарядка улучшена: {_player.CurrentCooldown:F2} с");
            UpdatePlayerUI();
        }

        private void NextEnemy(object sender, RoutedEventArgs e) => _enemyController.SpawnNext(_player.DefeatedCount);
        private void RepeatEnemy(object sender, RoutedEventArgs e) => _enemyController.Repeat(_player.DefeatedCount);

        private void SaveProgress_Click(object sender, RoutedEventArgs e)
        {
            _playerSaver.Save(_player, progressPath);
            AddLog("Прогресс сохранён");
        }

        private void LoadProgress_Click(object sender, RoutedEventArgs e)
        {
            if (!File.Exists(progressPath))
            {
                AddLog("Сохранения ещё нет");
                return;
            }

            _player = _playerSaver.Load(progressPath);
            AddLog($"Прогресс загружен: уровень {_player.Lvl}, золото {_player.Gold}");
            _enemyController.SpawnNext(_player.DefeatedCount);
        }

        // ---------- Вывод в окно ----------

        private void UpdateCooldownUI()
        {
            CooldownBar.Value = _player.CooldownProgress;
            TxtCooldown.Text = _player.CanAttack ? "готово" : $"{_player.CooldownTimeLeft:F1} с";
        }

        private void UpdateEffectsUI()
        {
            EffectsList.Items.Clear();
            foreach (CActiveEffect effect in _player.Effects)
                EffectsList.Items.Add($"{effect.Name} — осталось {effect.getTimeLeft():F1} с");
        }

        private void AddLog(string message)
        {
            LogList.Items.Insert(0, message);
        }

        private void UpdatePlayerUI()
        {
            PlayerDamage.Text = _player.CurrentDamage.ToString();
            PlayerGold.Text = _player.Gold.ToString();
            PlayerLevel.Text = _player.Lvl.ToString();
            UpgradeCost.Text = $"цена: {_player.UpgradeCost}";
            TxtCooldownLevel.Text = $"Перезарядка ({_player.CurrentCooldown:F2} с)";
            CooldownUpgradeCost.Text = $"цена: {_player.CooldownUpgradeCost}";
        }

        private void ShowEnemyImage(IEnemy enemy)
        {
            if (string.IsNullOrEmpty(enemy.Icon))
            {
                EnemyImage.Source = null;
                return;
            }

            try
            {
                string iconName = enemy.Icon.Replace("\"", "").Trim();
                string cleanPath = FindIconPath(iconName);

                if (System.IO.File.Exists(cleanPath))
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(cleanPath, UriKind.Absolute);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();

                    EnemyImage.Source = bitmap;
                }
                else
                {
                    EnemyName.Text = "Файл картинки не найден по пути!";
                    EnemyImage.Source = null;
                }
            }
            catch (Exception ex)
            {
                EnemyName.Text = $"Ошибка картинки: {ex.Message}";
                EnemyImage.Source = null;
            }
        }

        // Редактор сохраняет только имя файла иконки ("goblin_1.png"),
        // поэтому если файла нет по прямому пути — ищем его во всей папке icons
        private string FindIconPath(string iconName)
        {
            string path = System.IO.Path.IsPathRooted(iconName)
                ? iconName
                : System.IO.Path.Combine(AppContext.BaseDirectory, iconName);
            if (File.Exists(path)) return path;

            string iconsDir = System.IO.Path.Combine(AppContext.BaseDirectory, "icons");
            if (Directory.Exists(iconsDir))
            {
                string[] found = Directory.GetFiles(iconsDir, System.IO.Path.GetFileName(iconName), SearchOption.AllDirectories);
                if (found.Length > 0) return found[0];
            }
            return path;
        }
    }
}
