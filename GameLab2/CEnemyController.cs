namespace GameLab2
{
    // Контроллер противников (ЛР5): выбор/замена противника и атака по нему.
    // Раньше это делало окно напрямую. Теперь контроллер только сообщает
    // через события, что произошло, а окно решает, как это показать.
    internal class CEnemyController
    {
        public event EnemyEvent? enemyChanged; // появился новый противник (или заменён)
        public event EnemyEvent? enemyDamaged; // текущий противник получил урон / вылечился
        public event EnemyEvent? enemyKilled;  // текущий противник погиб

        private EnemyList enemyList = new EnemyList();
        private IEnemy? current;

        public IEnemy? Current => current;

        public void LoadTemplates(string path)
        {
            enemyList.LoadFromJson(path);
        }

        public void SpawnNext(int defeatedCount)
        {
            SetCurrent(enemyList.GetNextEnemy(defeatedCount));
        }

        public void Repeat(int defeatedCount)
        {
            SetCurrent(enemyList.RepeatLast(defeatedCount));
        }

        // Смена текущего противника: отписываемся от старого, подписываемся на нового
        private void SetCurrent(IEnemy enemy)
        {
            if (current != null)
                current.damaged -= OnCurrentDamaged; // -= : старый противник нам больше не нужен

            current = enemy;
            current.damaged += OnCurrentDamaged;

            enemyChanged?.Invoke(this, new CEnemyEventArgs(current, new BigNumber("0"),
                                                           $"Появился: {current.Name} ({current.TypeTitle})"));
        }

        // Событие противника "пробрасываем" дальше, подписчикам контроллера.
        // Окно подписывается один раз на контроллер, а не на каждого нового противника.
        private void OnCurrentDamaged(object sender, CEnemyEventArgs e)
        {
            enemyDamaged?.Invoke(this, e);
        }

        // Атака игрока по текущему противнику (с учётом перезарядки)
        public void Attack(Player player)
        {
            if (current == null || !player.TryAttack())
                return;

            BigNumber damage = player.DealDamage();

            // TakeDamage вызывается через интерфейс IEnemy — сработает версия нужного типа
            bool isDead = current.TakeDamage(damage, out BigNumber reward);

            if (isDead)
            {
                player.AddGold(reward);
                player.AddKill();
                enemyKilled?.Invoke(this, new CEnemyEventArgs(current, damage,
                                                              $"{current.Name} побеждён, +{reward} золота"));
                SpawnNext(player.DefeatedCount);
            }
        }
    }
}
