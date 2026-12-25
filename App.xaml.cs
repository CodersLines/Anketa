using System.Windows; // Подключаем окна и события WPF.

namespace Kursah11; // Помещаем объявленные ниже типы в пространство имён Kursah11.

// Запуск приложения. Главное окно задаётся свойством StartupUri в App.xaml.
// partial объединяет этот код с частью класса, которую WPF создаёт из App.xaml.
public partial class App : Application
{
    // Функция OnStartup — запуск приложения.
    /// <summary>
    /// После закрытия главного окна завершает процесс, даже если оставались вспомогательные окна.
    /// </summary>
    // override заменяет стандартный обработчик запуска, e содержит параметры запуска.
    protected override void OnStartup(StartupEventArgs e)
    {
        ShutdownMode = ShutdownMode.OnMainWindowClose; // Завершаем приложение при закрытии главного окна.
        base.OnStartup(e); // Вызываем стандартную логику WPF и передаём параметры запуска.
    }
}
