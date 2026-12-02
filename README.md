# Лабораторная работа №5 — Делегаты и события

| Задание | Где | Что сделано |
|---|---|---|
| 1. Кликер на время | папка `GameLab3` (`GameLab3.slnx`) | `CController` с делегатом `SceneEvent` и событиями `addObject` / `removeObject`; аргументы `CControllerEventArgs : EventArgs`; окно подписывается в конструкторе, лог — отдельный обработчик |
| 2. Игра-кликер | корень (`GameLab2.slnx`) | события сфер в `CBonusController`, событие `damaged` у противника (`IEnemy` / `CEnemy`), `CEnemyController` с событиями `enemyChanged` / `enemyDamaged` / `enemyKilled`; подписка в конструкторе `MainWindow` |

Ветки: `task1-events` (задание 1), `events` (TwoDashPlay31) и `events-ui` (Geperi) — задание 2.
