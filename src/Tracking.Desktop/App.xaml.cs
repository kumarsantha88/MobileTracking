using Prism.Ioc;
using Prism.Unity;
using Prism.Regions;
using System.Windows;
using Tracking.Desktop.Services;
using Tracking.Desktop.ViewModels;
using Tracking.Desktop.Views;
namespace Tracking.Desktop;
public partial class App : PrismApplication
{
    protected override Window CreateShell() => Container.Resolve<MainWindow>();
    protected override void OnInitialized()
    {
        base.OnInitialized();
        Container.Resolve<IRegionManager>().RequestNavigate("MainRegion", nameof(DashboardView));
    }
    protected override void RegisterTypes(IContainerRegistry registry)
    {
        registry.RegisterSingleton<TrackingApiService>();
        registry.RegisterForNavigation<DashboardView, DashboardViewModel>();
    }
}
