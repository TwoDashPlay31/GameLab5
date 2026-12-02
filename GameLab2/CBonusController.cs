using System;
using System.Collections.Generic;
using System.Windows;

namespace GameLab2
{
    // Контроллер бонусных сфер (адаптированный CController из GameLab3).
    // Вся логика появления / исчезновения / сбора сфер здесь, а не в окне.
    // С ЛР5 контроллер НЕ трогает Canvas окна: он только сообщает через события,
    // что сфера появилась или исчезла, а рисует/убирает её подписчик (окно).
    internal class CBonusController
    {
        // События на основе делегата SceneEvent
        public event SceneEvent? addObject;    // сфера появилась
        public event SceneEvent? removeObject; // сфера исчезла (собрана или истекла)

        // Все сферы хранятся в ОДНОМ списке через тип базового класса.
        // Благодаря полиморфизму контроллеру не важно, какая это сфера:
        // он просто вызывает onClick(), а нужный override выбирается сам.
        private List<CCollectable> objects;

        private Random rng;
        private Size sceneSize;
        private double time;            // сколько прошло с последнего появления
        private double nextSpawnTime;   // через сколько появится следующая сфера

        private double minSpawnTime = 2.0;
        private double maxSpawnTime = 5.0;
        private double minLifetime = 2.0;
        private double maxLifetime = 4.0;
        private double minSpriteSize = 28;
        private double maxSpriteSize = 40;

        public CBonusController(Size sceneSize)
        {
            rng = new Random();
            objects = new List<CCollectable>();
            this.sceneSize = sceneSize;
            time = 0;
            nextSpawnTime = RandomBetween(minSpawnTime, maxSpawnTime);
        }

        public List<CCollectable> Objects => objects;

        public void setSceneSize(Size size) { sceneSize = size; }

        private double RandomBetween(double min, double max)
        {
            return rng.NextDouble() * (max - min) + min;
        }

        // Создаёт сферу случайного типа в случайной точке зоны клика.
        // goldForSphere — сколько золота даст жёлтая сфера (зависит от текущего врага)
        public CCollectable spawnObject(BigNumber goldForSphere)
        {
            double size = RandomBetween(minSpriteSize, maxSpriteSize);
            double lifetime = RandomBetween(minLifetime, maxLifetime);
            Point position = new Point(
                rng.NextDouble() * Math.Max(0, sceneSize.Width - size),
                rng.NextDouble() * Math.Max(0, sceneSize.Height - size));

            CCollectable newObj;
            int roll = rng.Next(0, 100);
            if (roll < 40)
                newObj = new CGoldSphere(position, size, lifetime, goldForSphere);
            else if (roll < 70)
                newObj = new CDamageSphere(position, size, lifetime);
            else
                newObj = new CCooldownSphere(position, size, lifetime);

            objects.Add(newObj);

            // событие вместо canvas.Children.Add(...): "?." — вызвать, только если есть подписчики
            addObject?.Invoke(this, new CSceneEventArgs(newObj.getSprite()));
            return newObj;
        }

        // Убрать сферу: оповещаем подписчиков и удаляем из списка
        private void destroyObject(CCollectable obj, string message)
        {
            CSceneEventArgs e = new CSceneEventArgs(obj.getSprite());
            e.msg = message;
            removeObject?.Invoke(this, e);
            objects.Remove(obj);
        }

        // Тик: появление новых сфер и удаление тех, у кого кончилось время жизни
        public void update(double delta, BigNumber goldForSphere)
        {
            time += delta;
            if (time >= nextSpawnTime && sceneSize.Width > 0 && sceneSize.Height > 0)
            {
                time = 0;
                nextSpawnTime = RandomBetween(minSpawnTime, maxSpawnTime);
                spawnObject(goldForSphere);
            }

            for (int i = objects.Count - 1; i >= 0; i--)
            {
                if (objects[i].updateLifetime(delta))
                    destroyObject(objects[i], ""); // истекла — сообщения в лог нет
            }
        }

        // Клик по зоне: если попали по сфере — применяем её эффект и убираем её.
        // Возвращает true, если клик попал по сфере.
        public bool mouseClick(Point mousePosition, Player player)
        {
            for (int i = objects.Count - 1; i >= 0; i--)
            {
                CCollectable obj = objects[i];
                if (obj.onClick(player, mousePosition)) // полиморфный вызов
                {
                    destroyObject(obj, $"Сфера: {obj.Title}");
                    return true;
                }
            }
            return false;
        }

        public void clear()
        {
            for (int i = objects.Count - 1; i >= 0; i--)
                destroyObject(objects[i], "");
        }
    }
}
