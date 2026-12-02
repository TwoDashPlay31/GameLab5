using System;

namespace GameLab2
{
    // Делегат для событий противника (появился, получил урон, погиб)
    public delegate void EnemyEvent(object sender, CEnemyEventArgs e);

    // Данные события противника: сам противник, сколько урона прошло и сообщение для лога.
    // Вместо спрайта (как в CSceneEventArgs) здесь ссылка на противника.
    public class CEnemyEventArgs : EventArgs
    {
        public IEnemy enemy;
        public BigNumber damage;
        public string msg = "";

        public CEnemyEventArgs(IEnemy enemy, BigNumber damage, string msg)
        {
            this.enemy = enemy;
            this.damage = damage;
            this.msg = msg;
        }
    }
}
