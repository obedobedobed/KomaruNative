using System.Diagnostics;
using Android.Content;
using Android.Graphics;
using Android.Views;

namespace KomaruNative;

public class GameView : View
{
    private float playerX;
    private float playerY;
    private float velocityX;
    private float velocityY;
    private float playerRadius = 60f;
    private float playerSpeed = 300f;
    private Bitmap? playerSprite;

    private float enemyX;
    private float enemyY;
    private float enemyRadius = 70f;
    private float enemySpeed = 150f;
    private Bitmap? enemySprite;

    private const float RESTART_BUTTON_SIZE_X = 300f;
    private const float RESTART_BUTTON_SIZE_Y = 140f;
    private const float RESTART_BUTTON_CENTER_OFFSET = 400f;
    private float restartButtonLeft;
    private float restartButtonRight;
    private float restartButtonTop;
    private float restartButtonBottom;

    private int coinsCollected = 0;
    private float currentCoinX;
    private float currentCoinY;
    private bool coinAvaible = false;
    private float coinRadius = 40f;

    private Color rainbow;
    private Stopwatch time;
    private float lastTime;
    private bool gameOver;

    private readonly Paint paint = new()
    {
        AntiAlias = true,
        TextSize = 60
    };

    public GameView(Context context) : base(context)
    {
        SetBackgroundColor(Color.Rgb(20, 24, 32));
        time = Stopwatch.StartNew();

        playerSprite = BitmapFactory.DecodeResource(Resources, Resource.Drawable.player);
        enemySprite = BitmapFactory.DecodeResource(Resources, Resource.Drawable.enemy);
    }

    private void Update()
    {
        float totalTime = (float)time.Elapsed.TotalSeconds;
        float deltaTime = totalTime - lastTime;

        rainbow = new Color
        (
            (byte)((MathF.Sin(totalTime * 2) * 0.5f + 0.5f) * 255),
            (byte)((MathF.Sin(totalTime * 2 + 2) * 0.5f + 0.5f) * 255),
            (byte)((MathF.Sin(totalTime * 2 + 4) * 0.5f + 0.5f) * 255)
        );

        if (!gameOver)
        {
            playerX += velocityX * deltaTime;
            playerY += velocityY * deltaTime;

            float enemyToPlayerX = playerX - enemyX;
            float enemyToPlayerY = playerY - enemyY;
            float enemyToPlayerLength = MathF.Sqrt(enemyToPlayerX * enemyToPlayerX + enemyToPlayerY * enemyToPlayerY);

            if (enemyToPlayerLength > 0)
            {
                enemyX += enemyToPlayerX / enemyToPlayerLength * enemySpeed * deltaTime;
                enemyY += enemyToPlayerY / enemyToPlayerLength * enemySpeed * deltaTime;
            }

            if (enemyToPlayerLength < playerRadius + enemyRadius)
            {
                gameOver = true;
            }

            if (!coinAvaible)
            {
                currentCoinX = Random.Shared.Next(30, Width - 30);
                currentCoinY = Random.Shared.Next(30, Height - 30);
                coinAvaible = true;
            }

            float coinToPlayerX = playerX - currentCoinX;
            float coinToPlayerY = playerY - currentCoinY;
            float coinToPlayerLength = MathF.Sqrt(coinToPlayerX * coinToPlayerX + coinToPlayerY * coinToPlayerY);

            if (coinToPlayerLength < playerRadius + coinRadius)
            {
                coinsCollected++;
                coinAvaible = false;
            }
        }

        CheckBounds();
        
        lastTime = totalTime;
    }

    private void CheckBounds()
    {
        if (playerX + playerRadius > Width)
        {
            playerX = Width - playerRadius;
            velocityX = 0;
        }

        if (playerX - playerRadius < 0)
        {
            playerX = playerRadius;
            velocityX = 0;
        }

        if (playerY + playerRadius > Height)
        {
            playerY = Height - playerRadius;
            velocityY = 0;
        }

        if (playerY - playerRadius < 0)
        {
            playerY = playerRadius;
            velocityY = 0;
        }
    }

    private void GameLoop()
    {
        Update();

        PostInvalidateDelayed(16);
    }

    protected override void OnSizeChanged(int w, int h, int oldw, int oldh)
    {
        base.OnSizeChanged(w, h, oldw, oldh);

        playerX = Width / 2f;
        playerY = Height / 2f;

        restartButtonLeft = Width / 2 - RESTART_BUTTON_SIZE_X / 2;
        restartButtonRight = Width / 2 + RESTART_BUTTON_SIZE_X / 2;
        restartButtonTop = Height / 2 + RESTART_BUTTON_CENTER_OFFSET - RESTART_BUTTON_SIZE_Y / 2;
        restartButtonBottom = Height / 2 + RESTART_BUTTON_CENTER_OFFSET + RESTART_BUTTON_SIZE_Y / 2;
    }

    public override bool OnTouchEvent(MotionEvent? e)
    {
        if (e == null)
        {
            return false;
        }

        if (!gameOver)
        {
            switch (e?.Action)
            {
                case MotionEventActions.Down:
                case MotionEventActions.Move:
                    float dirX = e.GetX() - playerX;
                    float dirY = e.GetY() - playerY;
                    float length = MathF.Sqrt(dirX * dirX + dirY * dirY);

                    if (length > 0)
                    {
                        velocityX = dirX / length * playerSpeed;
                        velocityY = dirY / length * playerSpeed;
                    }
                    break;
                case MotionEventActions.Up:
                case MotionEventActions.Cancel:
                    velocityX = 0;
                    velocityY = 0;
                    break;
            }
        }
        else
        {
            if (e?.Action == MotionEventActions.Down)
            {
                float touchX = e.GetX();
                float touchY = e.GetY();
                if (touchX > restartButtonLeft && touchX < restartButtonRight &&
                    touchY > restartButtonTop && touchY < restartButtonBottom)
                {
                    playerX = Width / 2;
                    playerY = Height / 2;
                    velocityX = 0;
                    velocityY = 0;
                    playerRadius = 60f;
                    playerSpeed = 300f;

                    enemyX = 0;
                    enemyY = 0;
                    enemyRadius = 70f;
                    enemySpeed = 150f;

                    coinsCollected = 0;
                    coinAvaible = false;
                    gameOver = false;
                }
            }
        }

        return true;
    }

    protected override void OnDraw(Canvas canvas)
    {
        base.OnDraw(canvas);

        paint.Color = new Color(255, 255, 255);

        if (playerSprite != null)
        {
            var rect = new RectF(playerX - playerRadius, playerY - playerRadius, playerX + playerRadius, playerY + playerRadius);
            canvas.DrawBitmap(playerSprite, null, rect, paint);
        }

        if (enemySprite != null)
        {
            var rect = new RectF(enemyX - enemyRadius, enemyY - enemyRadius, enemyX + enemyRadius, enemyY + enemyRadius);
            canvas.DrawBitmap(enemySprite, null, rect, paint);
        }

        paint.Color = new Color(255, 255, 0);
        canvas.DrawCircle(currentCoinX, currentCoinY, coinRadius, paint);

        paint.Color = new Color(255, 255, 255);
        paint.TextAlign = Paint.Align.Left;
        canvas.DrawText($"Coins collected: {coinsCollected}", 10, 10 - paint.Ascent(), paint);

        if (gameOver)
        {
            paint.Color = new Color(0, 0, 0, 200);
            canvas.DrawRect(0, 0, Width, Height, paint);
            paint.Color = new Color(255, 255, 255);
            paint.TextAlign = Paint.Align.Center;
            canvas.DrawText("Game Over!", Width / 2, Height / 2 + paint.Ascent(), paint);
            canvas.DrawText($"Coins collected: {coinsCollected}", Width / 2, Height / 2 - paint.Ascent(), paint);
            paint.Color = new Color(0, 51, 179);
            canvas.DrawRoundRect(restartButtonLeft, restartButtonTop, restartButtonRight, restartButtonBottom, 50, 50, paint);
            paint.Color = new Color(255, 255, 255);
            var restartButtonTextBounds = new Rect();
            paint.GetTextBounds("Restart", 0, "Restart".Length, restartButtonTextBounds);
            canvas.DrawText("Restart", Width / 2, Height / 2 + RESTART_BUTTON_CENTER_OFFSET + restartButtonTextBounds.Height() / 2, paint);
        }

        GameLoop();
    }
}