# WpfCoordinateTransforms — кратко

## Файлы
- **WpfCoordinateTransforms.csproj** — конфигурация проекта .NET/WPF.
- **App.xaml / App.xaml.cs** — точка входа приложения.
- **MainWindow.xaml** — визуальная разметка окна, Canvas и элементы.
- **MainWindow.xaml.cs** — вся логика преобразования координат и взаимодействий.

## Что за что отвечает
- **Canvas `RootCanvas`** — главный контейнер для размещения и перетаскивания элементов.
- **Rectangle с RotateTransform(45°)** — пример элемента с поворотом.
- **Button / TextBox** — дополнительные элементы для теста.
- **Ellipse `MyEllipse`** — элемент, у которого меняются масштаб и поворот.

## Контролы (верхняя панель)
- **Показать координаты** — выводит центр выбранного элемента:
  - локальные координаты → `ConvertLocalToGlobal` → глобальные.
- **Слайдер “Масштаб Ellipse”** — меняет `ScaleTransform` эллипса.
- **Слайдер “Поворот Ellipse”** — меняет `RotateTransform` эллипса.
- **Чекбокс “Отслеживать курсор”** — курсор окна → `ConvertGlobalToLocal` выбранного элемента.

## Основные методы
- `ConvertLocalToGlobal(UIElement, Point)` — локальные → глобальные (окно).
- `ConvertGlobalToLocal(UIElement, Point)` — глобальные (окно) → локальные.
- `GetElementLocalCenter(FrameworkElement)` — получает “центр” элемента с учётом CenterX/CenterY трансформаций.
- Drag&Drop: `Element_MouseLeftButtonDown/Move/Up` — перетаскивание по Canvas.

## Как запустить
- Открыть `WpfCoordinateTransforms.csproj` в Visual Studio 2022+.
- Целевая платформа: `net6.0-windows` (WPF включен через `<UseWPF>true</UseWPF>`).
