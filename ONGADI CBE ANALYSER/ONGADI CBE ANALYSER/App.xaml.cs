namespace ONGADI_CBE_ANALYSER
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new MainPage()) { Title = "ONGADI CBE ANALYSER" };
        }
    }
}
