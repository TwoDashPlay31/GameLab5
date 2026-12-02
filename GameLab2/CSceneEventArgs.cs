using System;
using System.Windows.Shapes;

namespace GameLab2
{
    // Делегат для событий сцены (появление / исчезновение бонусной сферы).
    // Описывает СИГНАТУРУ метода-обработчика: (кто вызвал, данные события).
    public delegate void SceneEvent(object sender, CSceneEventArgs e);

    // Данные события сцены: какой спрайт добавить/убрать и сообщение для лога.
    // Наследуется от EventArgs — стандартный базовый класс аргументов событий в .NET.
    public class CSceneEventArgs : EventArgs
    {
        public Ellipse sprite;
        public string msg = "";

        public CSceneEventArgs(Ellipse sprite)
        {
            this.sprite = sprite;
        }
    }
}
