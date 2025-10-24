
namespace MauiAppLogin
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new AppShell();
        }
        protected override Window CreateWindow(IActivationState? activationState)
        {
            var janela = base.CreateWindow(activationState);

            janela.Height = 800;
            janela.Width = 450;

            return janela;
        }
    } 
}
