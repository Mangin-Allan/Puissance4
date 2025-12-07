using ModelPuissance4;

namespace Puissance4App
{
    public partial class App : Application
    {

        public IScoreManager MyScoreBoard { get; set; }
        public IGameManager MyGame { get; set; } = null;
        public Puissance4Manager Pm { get; set; }

        public App()
        {
            MyScoreBoard = new ScorePersistance(FileSystem.AppDataDirectory);
            MyGame = new GamePersistent();
            Pm = new Puissance4Manager(MyScoreBoard,MyGame);
            InitializeComponent();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            var window = new Window(new AppShell());
            window.MinimumWidth = 800;
            window.MinimumHeight = 500;
            return window;
        }
    }
}