namespace Kvalik26.Services;

public class NavigationService : INavigationService
{
    private readonly MainWindow _mainWindow;

    public NavigationService(MainWindow mainWindow)
    {
        _mainWindow = mainWindow;
    }

    public void NavigateTo(string viewName, object? parameter = null)
    {
        _mainWindow.NavigateTo(viewName, parameter);
    }
}
