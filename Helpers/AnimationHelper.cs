using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;

namespace MiniTodo.Helpers
{
    /// <summary>
    /// 动画辅助类，处理卡片动画效果
    /// </summary>
    public static class AnimationHelper
    {
        /// <summary>
        /// 创建完成/取消完成动画
        /// </summary>
        public static Storyboard CreateCompletionAnimation(Border card, bool completed)
        {
            TransformGroup transforms = EnsureMutableTransforms(card);
            ScaleTransform scale = transforms.Children[0] as ScaleTransform;
            TranslateTransform translate = transforms.Children[1] as TranslateTransform;

            var storyboard = new Storyboard();
            storyboard.FillBehavior = FillBehavior.Stop;

            if (scale != null)
            {
                storyboard.Children.Add(CreateDoubleAnimation(scale, ScaleTransform.ScaleXProperty, completed ? 0.97 : 1.0));
                storyboard.Children.Add(CreateDoubleAnimation(scale, ScaleTransform.ScaleYProperty, completed ? 0.97 : 1.0));
            }

            if (translate != null)
            {
                storyboard.Children.Add(CreateDoubleAnimation(translate, TranslateTransform.XProperty, completed ? 8.0 : 0.0));
            }

            storyboard.Children.Add(CreateDoubleAnimation(card, UIElement.OpacityProperty, completed ? 0.66 : 1.0));

            return storyboard;
        }

        /// <summary>
        /// 应用卡片状态（无动画）
        /// </summary>
        public static void ApplyCardState(Border card, bool completed, string doneColor, string itemColor)
        {
            TransformGroup transforms = EnsureMutableTransforms(card);
            ScaleTransform scale = transforms.Children[0] as ScaleTransform;
            TranslateTransform translate = transforms.Children[1] as TranslateTransform;

            card.Opacity = completed ? 0.66 : 1.0;
            card.Background = new SolidColorBrush((Color)ColorConverter.ConvertFromString(completed ? doneColor : itemColor));

            if (scale != null)
            {
                scale.ScaleX = completed ? 0.97 : 1.0;
                scale.ScaleY = completed ? 0.97 : 1.0;
            }

            if (translate != null)
            {
                translate.X = completed ? 8.0 : 0.0;
            }
        }

        private static DoubleAnimation CreateDoubleAnimation(DependencyObject target, DependencyProperty property, double to)
        {
            var animation = new DoubleAnimation
            {
                To = to,
                Duration = TimeSpan.FromMilliseconds(220),
                EasingFunction = new QuadraticEase { EasingMode = EasingMode.EaseOut }
            };
            Storyboard.SetTarget(animation, target);
            Storyboard.SetTargetProperty(animation, new PropertyPath(property));
            return animation;
        }

        private static TransformGroup EnsureMutableTransforms(Border card)
        {
            TransformGroup group = card.RenderTransform as TransformGroup;
            bool invalid =
                group == null ||
                group.IsFrozen ||
                group.Children.Count < 2 ||
                !(group.Children[0] is ScaleTransform) ||
                !(group.Children[1] is TranslateTransform) ||
                group.Children[0].IsFrozen ||
                group.Children[1].IsFrozen;

            if (!invalid)
            {
                return group;
            }

            var newGroup = new TransformGroup();
            newGroup.Children.Add(new ScaleTransform(1.0, 1.0));
            newGroup.Children.Add(new TranslateTransform(0.0, 0.0));
            card.RenderTransform = newGroup;
            return newGroup;
        }
    }
}
