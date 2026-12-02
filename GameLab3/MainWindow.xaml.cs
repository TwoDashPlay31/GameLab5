using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Threading;

namespace GameLab3
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {

        private CPlayer player;
        private CController controller;
        private DispatcherTimer timer;
        private double gameTimeElapsed;
        private const double maxGameTime = 30.0;

        public MainWindow()
        {
            InitializeComponent();

            player = new CPlayer(1.5);

            // Контроллер создаётся ОДИН раз, и на его события подписываемся здесь, в конструкторе.
            // (Если создавать контроллер на каждую игру, пришлось бы каждый раз подписываться заново.)
            controller = new CController(1.0, 0, new Size(600, 400));
            controller.addObject += addObjectInScene;
            controller.removeObject += removeObjectFromScene;
            controller.removeObject += logMessage; // второй обработчик на то же событие

            timer = new DispatcherTimer();
            timer.Interval = new TimeSpan(0, 0, 0, 0, 100);
            timer.Tick += Timer_Tick;
        }

        // Обработчик события addObject: добавить спрайт на сцену
        public void addObjectInScene(object sender, CControllerEventArgs e)
        {
            GameCanvas.Children.Add(e.sprite);
        }

        // Обработчик события removeObject: убрать спрайт со сцены
        public void removeObjectFromScene(object sender, CControllerEventArgs e)
        {
            GameCanvas.Children.Remove(e.sprite);
        }

        // Отдельный обработчик того же события removeObject: запись в лог
        public void logMessage(object sender, CControllerEventArgs e)
        {
            if (e.msg != "")
                LogList.Items.Insert(0, e.msg);
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            controller.update(0.1);
            player.update(0.1);

            gameTimeElapsed += 0.1;
            TxtTime.Text = $"{gameTimeElapsed:F1} с";
            TimeBar.Value = gameTimeElapsed;

            TxtScore.Text = $"{controller.Points:F0}";

            if (gameTimeElapsed >= maxGameTime)
            {
                timer.Stop();
                controller.clear(); // уберёт все шарики через событие removeObject
                TxtHint.Text = "Игра окончена. Нажмите «Начать игру», чтобы сыграть ещё раз";
                TxtHint.Visibility = Visibility.Visible;
                LogList.Items.Insert(0, $"Игра окончена. Счёт: {controller.Points:F0}");
                MessageBox.Show($"Игра окончена! Вы набрали {controller.Points:F0} очков.", "Финиш");
                BtnStart.IsEnabled = true;
            }
        }

        private void GameCanvas_MouseDown(object sender, MouseButtonEventArgs e)
        {
            if (!timer.IsEnabled || !player.tryClick()) return;

            Point mousePosition = e.GetPosition(GameCanvas);

            controller.mouseClick(mousePosition, player);

            TxtScore.Text = $"{controller.Points:F0}";
        }

        private void BtnStart_Click(object sender, RoutedEventArgs e)
        {
            LogList.Items.Clear();
            gameTimeElapsed = 0;

            TxtScore.Text = "0";
            TxtTime.Text = "0,0 с";
            TimeBar.Value = 0;
            TxtHint.Visibility = Visibility.Collapsed;

            Size sceneSize = new Size(GameCanvas.ActualWidth, GameCanvas.ActualHeight);

            if (sceneSize.Width == 0 || sceneSize.Height == 0)
            {
                sceneSize = new Size(600, 400);
            }

            controller.restart(sceneSize);

            BtnStart.IsEnabled = false;

            timer.Start();
            LogList.Items.Insert(0, "Игра началась!");
        }
    }
}
