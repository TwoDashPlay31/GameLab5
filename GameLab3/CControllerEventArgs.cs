using System;
using System.Windows.Shapes;

namespace GameLab3
{
    // Аргументы событий контроллера: какой спрайт добавить/убрать со сцены
    // и сообщение для лога. Наследуется от EventArgs — стандартный базовый
    // класс для данных события в .NET (так принято, и так ожидают обработчики).
    public class CControllerEventArgs : EventArgs
    {
        public Ellipse sprite;
        public string msg = "";

        public CControllerEventArgs(Ellipse sprite)
        {
            this.sprite = sprite;
        }
    }
}
