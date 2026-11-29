using System.Windows;
using Microsoft.Extensions.DependencyInjection;
using PhotoSequence.App.Services;
using PhotoSequence.App.ViewModels;
using PhotoSequence.Core.Interfaces;
using PhotoSequence.Core.Services;
using PhotoSequence.Infrastructure.FileSystem;

namespace PhotoSequence.App;

public partial class App : Application
{
    private ServiceProvider? _serviceProvider;

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        var services = new ServiceCollection();

        services.AddSingleton<IFolderPicker, WpfFolderPicker>();
        services.AddSingleton<IPhotoScanner, PhotoScanner>();
        
        services.AddSingleton<PhotoThumbnailProvider>();

        services.AddSingleton<RenamePlanner>();
        services.AddSingleton<IFileRenameService, FileRenameService>();
        
        services.AddSingleton<MainViewModel>();
        services.AddSingleton<MainWindow>();
        
        _serviceProvider = services.BuildServiceProvider();

        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();

        mainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _serviceProvider?.Dispose();
        base.OnExit(e);
    }
}