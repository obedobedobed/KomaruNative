namespace KomaruNative;

[Activity(Label = "Komaru Native", MainLauncher = true)]
public class MainActivity : Activity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        SetContentView(new GameView(this));
    }
}