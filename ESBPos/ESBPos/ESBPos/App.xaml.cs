using Entity.Services;
using ESBPos.Services;

namespace ESBPos
{
    public partial class App : Application
    {
        private readonly ILocalDatabaseService _databaseService;

        public App(ILocalDatabaseService databaseService)
        {
            InitializeComponent();
            _databaseService = databaseService;

            // Initialize database
            Task.Run(async () => await _databaseService.InitializeAsync());
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new MainPage()) { Title = "ESBPos" };
        }
    }
}
