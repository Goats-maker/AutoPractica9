using Microsoft.Extensions.DependencyInjection;

namespace AppSumaAuto
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new Suma());
        }
    }
}