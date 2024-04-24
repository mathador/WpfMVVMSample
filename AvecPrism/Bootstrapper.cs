using AvecPrism.Views;
using Prism.DryIoc;
using Prism.Ioc;
using System.Windows;

namespace AvecPrism;

public class Bootstrapper : PrismBootstrapper
{
    protected override DependencyObject CreateShell()
    {
        return Container.Resolve<MainWindow>();
    }

    protected override void RegisterTypes(IContainerRegistry containerRegistry)
    {
        //containerRegistry.Register<IForm, Form>
    }
}
