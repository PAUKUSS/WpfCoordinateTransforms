// MainWindow.xaml.cs
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;

namespace WpfCoordinateTransforms
{
    public partial class MainWindow : Window
    {
        private FrameworkElement? _selected;
        private bool _isDragging;
        private Point _dragStartInElement;

        public MainWindow()
        {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e)
        {
            CompositionTarget.Rendering += CompositionTarget_Rendering;
        }

        private Point ConvertLocalToGlobal(UIElement element, Point localPoint)
        {
            var window = Window.GetWindow(this);
            if (window == null) return new Point(double.NaN, double.NaN);
            return element.TransformToAncestor(window).Transform(localPoint);
        }

        private Point ConvertGlobalToLocal(UIElement element, Point globalPoint)
        {
            var window = Window.GetWindow(this);
            if (window == null) return new Point(double.NaN, double.NaN);
            return element.TransformToAncestor(window).Inverse.Transform(globalPoint);
        }

        private Point GetElementLocalCenter(FrameworkElement el)
        {
            double x = el.ActualWidth / 2.0, y = el.ActualHeight / 2.0;

            if (el.RenderTransform is TransformGroup tg)
            {
                foreach (var tr in tg.Children)
                {
                    if (tr is ScaleTransform s && !double.IsNaN(s.CenterX) && !double.IsNaN(s.CenterY))
                    { x = s.CenterX; y = s.CenterY; }
                    else if (tr is RotateTransform r && !double.IsNaN(r.CenterX) && !double.IsNaN(r.CenterY))
                    { x = r.CenterX; y = r.CenterY; }
                }
            }
            else if (el.RenderTransform is ScaleTransform s2) { x = s2.CenterX; y = s2.CenterY; }
            else if (el.RenderTransform is RotateTransform r2) { x = r2.CenterX; y = r2.CenterY; }

            return new Point(x, y);
        }

        private void ShowCoordinates_Click(object sender, RoutedEventArgs e)
        {
            var el = _selected ?? MyEllipse;
            if (el == null) return;

            var name = !string.IsNullOrWhiteSpace(el.Name) ? el.Name : el.GetType().Name;
            var localPoint = GetElementLocalCenter(el);
            var globalPoint = ConvertLocalToGlobal(el, localPoint);

            MessageBox.Show(
                $"Выбран: {name}\n" +
                $"Локальные: ({localPoint.X:F1}; {localPoint.Y:F1})\n" +
                $"Глобальные: ({globalPoint.X:F1}; {globalPoint.Y:F1})");
        }

        private void Element_MouseLeftButtonDown(object sender, MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement el)
            {
                _selected = el;
                if (Equals(el.Tag, "draggable"))
                {
                    _isDragging = true;
                    el.CaptureMouse();
                    _dragStartInElement = e.GetPosition(el);
                }
            }
        }

        private void Element_MouseMove(object sender, MouseEventArgs e)
        {
            if (_isDragging && sender is FrameworkElement el && Equals(el.Tag, "draggable"))
            {
                var posInCanvas = e.GetPosition(RootCanvas);
                Canvas.SetLeft(el, posInCanvas.X - _dragStartInElement.X);
                Canvas.SetTop(el, posInCanvas.Y - _dragStartInElement.Y);
            }
        }

        private void Element_MouseLeftButtonUp(object sender, MouseButtonEventArgs e)
        {
            if (sender is FrameworkElement el)
            {
                _isDragging = false;
                el.ReleaseMouseCapture();
            }
        }

        private void CompositionTarget_Rendering(object? sender, EventArgs e)
        {
            var el = _selected ?? MyEllipse;
            if (el == null) return;

            var name = !string.IsNullOrWhiteSpace(el.Name) ? el.Name : el.GetType().Name;
            var localCenter = GetElementLocalCenter(el);
            var globalCenter = ConvertLocalToGlobal(el, localCenter);

            CurrentLocalInfo.Text = $"Локальные (центр {name}): ({localCenter.X:F1}; {localCenter.Y:F1})";
            CurrentGlobalInfo.Text = $"Глобальные (центр окна): ({globalCenter.X:F1}; {globalCenter.Y:F1})";

            if (TrackMouseCheck.IsChecked == true)
            {
                var mouseGlobal = Mouse.GetPosition(this);
                var mouseLocal = ConvertGlobalToLocal(el, mouseGlobal);
                StatusText.Text = $"Курсор локально {name}: ({mouseLocal.X:F1}; {mouseLocal.Y:F1})";
            }
        }

        private void ScaleSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (MyEllipse?.RenderTransform is TransformGroup tg)
            {
                foreach (var tr in tg.Children)
                    if (tr is ScaleTransform s) { s.ScaleX = e.NewValue; s.ScaleY = e.NewValue; }
            }
        }

        private void RotateSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (MyEllipse?.RenderTransform is TransformGroup tg)
            {
                foreach (var tr in tg.Children)
                    if (tr is RotateTransform r) r.Angle = e.NewValue;
            }
        }
    }
}
