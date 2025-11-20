using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace LAB2
{
    public static class UnitMovementAnimation
    {
        public static void AnimateToTarget(Unit unit, Point targetPosition, FrameworkElement visualElement, Action onCompleted = null)
        {
            if (visualElement == null) return;

            // Зупиняємо попередні анімації
            visualElement.BeginAnimation(Canvas.LeftProperty, null);
            visualElement.BeginAnimation(Canvas.TopProperty, null);

            // Розраховуємо тривалість анімації залежно від дистанції
            double distance = Math.Sqrt(Math.Pow(targetPosition.X - unit.Position.X, 2) +
                                      Math.Pow(targetPosition.Y - unit.Position.Y, 2));
            TimeSpan duration = TimeSpan.FromSeconds(distance * 0.03 + 0.3); // Мінімум 0.3 сек

            // Анімація по X
            DoubleAnimation xAnimation = new DoubleAnimation(
                targetPosition.X * 8 - 8,
                duration);
            xAnimation.EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut };

            // Анімація по Y
            DoubleAnimation yAnimation = new DoubleAnimation(
                targetPosition.Y * 6 - 8,
                duration);
            yAnimation.EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut };

            if (onCompleted != null)
            {
                yAnimation.Completed += (s, e) => onCompleted();
            }

            // Запускаємо анімації
            visualElement.BeginAnimation(Canvas.LeftProperty, xAnimation);
            visualElement.BeginAnimation(Canvas.TopProperty, yAnimation);

            // Оновлюємо позицію юніта
            unit.Position = targetPosition;
        }

        public static void AnimateAttack(Unit attacker, FrameworkElement visualElement)
        {
            if (visualElement?.RenderTransform is ScaleTransform scaleTransform)
            {
                // Зупиняємо попередні анімації
                scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, null);
                scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, null);

                // Анімація "удару" - швидке збільшення і повернення
                DoubleAnimation scaleAnimation = new DoubleAnimation(
                    1.3,
                    TimeSpan.FromSeconds(0.1));
                scaleAnimation.AutoReverse = true;

                scaleTransform.BeginAnimation(ScaleTransform.ScaleXProperty, scaleAnimation);
                scaleTransform.BeginAnimation(ScaleTransform.ScaleYProperty, scaleAnimation);
            }
        }
    }
}