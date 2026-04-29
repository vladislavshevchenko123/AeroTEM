using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;

namespace AeroTEM.Services;

public static class NavigationService
{
    private static Frame? _mainFrame;
    private static event EventHandler<NavigationEventArgs>? NavigationChanged;

    // Свойства для проверки возможности навигации
    public static bool CanGoBack => _mainFrame?.CanGoBack ?? false;
    public static bool CanGoForward => _mainFrame?.CanGoForward ?? false;

    // Инициализация (вызвать один раз при загрузке MainWindow)
    public static void Initialize(Frame mainFrame)
    {
        _mainFrame = mainFrame;
        if (_mainFrame != null)
        {
            _mainFrame.Navigated += OnNavigated;
        }
    }

    // Навигация по странице
    public static void NavigateTo(Page page, object? parameter)
    {
        if (_mainFrame == null)
            throw new InvalidOperationException("NavigationService не инициализирован. Вызовите Initialize() сначала.");

        _mainFrame.Navigate(page, parameter);
    }

    public static void NavigateTo(Page page)
    {
        if (_mainFrame == null)
            throw new InvalidOperationException("NavigationService не инициализирован. Вызовите Initialize() сначала.");

        _mainFrame.Navigate(page);
    }

    // Навигация с созданием нового экземпляра (БЕЗ параметра)
    public static void NavigateTo<T>() where T : Page, new()
    {
        NavigateTo(new T());
    }

    // Навигация с созданием нового экземпляра и ПЕРЕДАЧЕЙ параметра в конструктор
    public static void NavigateTo<T>(object? parameter) where T : Page
    {
        // Создаем страницу через конструктор с параметром
        var page = (T)Activator.CreateInstance(typeof(T), parameter);
        NavigateTo(page);
    }

    // Назад
    public static void GoBack()
    {
        if (_mainFrame != null && _mainFrame.CanGoBack)
            _mainFrame.GoBack();
    }

    // Вперед
    public static void GoForward()
    {
        if (_mainFrame != null && _mainFrame.CanGoForward)
            _mainFrame.GoForward();
    }

    // Обновить текущую страницу
    public static void Refresh()
    {
        if (_mainFrame?.Content is Page currentPage)
        {
            NavigateTo(currentPage);
        }
    }

    // Получить текущую страницу
    public static Page GetCurrentPage()
    {
        return _mainFrame?.Content as Page;
    }

    // Очистить историю
    public static void ClearHistory()
    {
        if (_mainFrame != null)
        {
            while (_mainFrame.CanGoBack)
                _mainFrame.RemoveBackEntry();
        }
    }

    // Подписка на событие навигации
    public static void SubscribeToNavigation(EventHandler<NavigationEventArgs> handler)
    {
        NavigationChanged += handler;
    }

    // Отписка от события
    public static void UnsubscribeFromNavigation(EventHandler<NavigationEventArgs> handler)
    {
        NavigationChanged -= handler;
    }

    private static void OnNavigated(object sender, System.Windows.Navigation.NavigationEventArgs e)
    {
        NavigationChanged?.Invoke(null, new NavigationEventArgs(e.Content as Page));
    }
}

public class NavigationEventArgs : EventArgs
{
    public Page CurrentPage { get; }

    public NavigationEventArgs(Page page)
    {
        CurrentPage = page;
    }
}