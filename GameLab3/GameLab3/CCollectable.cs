using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;

namespace GameLab3
{
    public abstract class CCollectable
    {
        Point position;
        protected Size size;
        double lifetime;
        protected Ellipse sprite;

        public CCollectable(Point position, double size, double lifetime)
        {
            this.position = position;
            this.size = new Size(size, size);
            this.lifetime = lifetime;

            sprite = new Ellipse();
            sprite.Fill = Brushes.BlueViolet;
            sprite.StrokeThickness = 2;
            sprite.Stroke = Brushes.Black;
            sprite.HorizontalAlignment = HorizontalAlignment.Center;
            sprite.VerticalAlignment = VerticalAlignment.Center;
            sprite.Width = this.size.Width;
            sprite.Height = this.size.Height;
            sprite.RenderTransform = new TranslateTransform(position.X, position.Y);
        }

        public abstract bool onClick(CPlayer player, CController controller, Point mousePosition);

        // Сообщение для лога после клика. virtual (а не abstract): есть разумный
        // текст по умолчанию, а наследники МОГУТ (но не обязаны) его переопределить.
        public virtual string getClickMessage()
        {
            return "Шарик собран";
        }

        public Ellipse getSprite() { return sprite; }

        public bool updateLifetime(double delta)
        {
            lifetime -= delta;
            return lifetime <= 0;
        }

        public bool isMouseOnObject(Point mousePosition)
        {
            double centerX = position.X + size.Width / 2;
            double centerY = position.Y + size.Height / 2;

            double distance = Math.Sqrt(Math.Pow(mousePosition.X - centerX, 2) +
                                        Math.Pow(mousePosition.Y - centerY, 2));
            return distance <= (size.Width / 2);
        }
    }
}
