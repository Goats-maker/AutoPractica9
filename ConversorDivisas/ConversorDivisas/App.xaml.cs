using Microsoft.Extensions.DependencyInjection;

namespace ConversorDivisas
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new Conversor());
        }
    }
}