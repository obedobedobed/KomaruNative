namespace KomaruNative;

[Activity(Label = "Komaru Native", MainLauncher = true)]
public class MainActivity : Activity
{
    private GameView? gameView;

    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        gameView = new GameView(this);
        SetContentView(gameView);
    }

    protected override void OnPause()
    {
        base.OnPause();
        gameView?.Pause();
        gameView?.PauseView();
    }

    protected override void OnResume()
    {
        base.OnResume();
        gameView?.ResumeView();
    }
}