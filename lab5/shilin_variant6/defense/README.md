# Дополнительный пример к защите ЛР № 5

Демонстрация двухуровневого списка на XAML: `TreeView` содержит два родительских `TreeViewItem`, у каждого — по одному дочернему `TreeViewItem`. Заголовок каждого элемента задан через `TreeViewItem.Header`: горизонтальный `StackPanel`, содержащий `RadioButton`, `Image` и `TextBlock`. `GroupName` объединяет переключатели по уровням. Изображения определены в `Window.Resources` как векторные `DrawingImage`, внешние картинки не требуются. `IsExpanded=True` открывает оба уровня сразу.

## Как показать
Открыть файл [TreeViewDemo.xaml](TreeViewDemo.xaml) в Visual Studio и показать разметку. Для запуска самостоятельного окна на Windows открыть папку defense в **Windows PowerShell** в режиме STA и выполнить:

```powershell
Add-Type -AssemblyName PresentationFramework
$reader = [System.Xml.XmlReader]::Create((Resolve-Path .\TreeViewDemo.xaml).Path)
try { $window = [Windows.Markup.XamlReader]::Load($reader) }
finally { $reader.Dispose() }
$window.ShowDialog()
```

При работе показать выбор переключателей на обоих уровнях, раскрытие и сворачивание списков.

## Исправления основной программы
- `MainWindow.xaml`: все определения строк и столбцов Grid используют звёздочные размеры; константы оставлены только у строк кнопок (36, 44, 46). `Auto` в ScrollViewer и `AutoGenerateColumns` не является размером ячейки и отвечает за прокрутку и генерацию столбцов.
- `MainWindow.xaml.cs`: для информирующих диалогов с OK введён общий заголовок «Каталог песен»; конкретная причина находится в тексте сообщения. Значок соответствует типу (Information, Warning, Error). Подтверждения с Yes/No остаются отдельным типом диалогов.
- На защите запустить приложение, изменить размер окна, свернуть/развернуть Expander (кнопки остаются доступны), вызвать сообщение проверки пустых полей и сохранить XML.
