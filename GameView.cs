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
    private Stopwatch playerDeathBlinkTimer = Stopwatch.StartNew();
    private bool playerDeathBlink;
    private const float PLAYER_GLOW_SIZE_MIN = 20;
    private const float PLAYER_GLOW_SIZE_MAX = 30;
    private float playerGlowSize = PLAYER_GLOW_SIZE_MIN;
    private bool playerGlowSizeScalingUp = true;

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

    private const float RESUME_BUTTON_SIZE_X = 300f;
    private const float RESUME_BUTTON_SIZE_Y = 140f;
    private const float RESUME_BUTTON_CENTER_OFFSET = 400f;
    private float resumeButtonLeft;
    private float resumeButtonRight;
    private float resumeButtonTop;
    private float resumeButtonBottom;

    private const float PAUSE_BUTTON_SIZE_X = 140f;
    private const float PAUSE_BUTTON_SIZE_Y = 140f;
    private const float PAUSE_BUTTON_BOUNDS_OFFSET = 30f;
    private float pauseButtonLeft;
    private float pauseButtonRight;
    private float pauseButtonTop;
    private float pauseButtonBottom;

    private int coinsCollected = 0;
    private float currentCoinX;
    private float currentCoinY;
    private bool coinAvaible = false;
    private float coinRadius = 40f;
    private Bitmap? coinSprite;
    private float coinWidthScale = 1f;
    private bool coinWidthScalingUp = false;

    private Color rainbow;
    private Stopwatch time;
    private float lastTime;
    private float roundTime;
    private bool gameOver = false;
    private bool pause = false;
    private bool viewPause = false;

    private readonly Paint paint = new Paint()
    {
        AntiAlias = true,
        TextSize = 60
    };

    private readonly Paint glowPaint = new Paint();

    public GameView(Context context) : base(context)
    {
        SetBackgroundColor(Color.Rgb(20, 24, 32));
        time = Stopwatch.StartNew();

        playerSprite = BitmapFactory.DecodeResource(Resources, Resource.Drawable.player);
        enemySprite = BitmapFactory.DecodeResource(Resources, Resource.Drawable.enemy);
        coinSprite = BitmapFactory.DecodeResource(Resources, Resource.Drawable.coin);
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

        if (!gameOver && !pause)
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

            roundTime += deltaTime;
        }

        if (gameOver)
        {
            if (playerDeathBlinkTimer.Elapsed.TotalSeconds >= 0.5)
            {
                playerDeathBlink = !playerDeathBlink;
                playerDeathBlinkTimer.Restart();
            }
        }

        if (playerGlowSizeScalingUp)
        {
            playerGlowSize += 25 * deltaTime;
            if (playerGlowSize >= PLAYER_GLOW_SIZE_MAX)
            {
                playerGlowSizeScalingUp = false;
            }
        }
        else
        {
            playerGlowSize -= 25 * deltaTime;
            if (playerGlowSize <= PLAYER_GLOW_SIZE_MIN)
            {
                playerGlowSizeScalingUp = true;
            }
        }

        if (coinWidthScalingUp)
        {
            coinWidthScale += 2.5f * deltaTime;
            if (coinWidthScale >= 1f)
            {
                coinWidthScalingUp = false;
            }
        }
        else
        {
            coinWidthScale -= 2.5f * deltaTime;
            if (coinWidthScale <= 0f)
            {
                coinWidthScalingUp = true;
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
        if (viewPause)
        {
            return;
        }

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

        resumeButtonLeft = Width / 2 - RESUME_BUTTON_SIZE_X / 2;
        resumeButtonRight = Width / 2 + RESUME_BUTTON_SIZE_X / 2;
        resumeButtonTop = Height / 2 + RESUME_BUTTON_CENTER_OFFSET - RESUME_BUTTON_SIZE_Y / 2;
        resumeButtonBottom = Height / 2 + RESUME_BUTTON_CENTER_OFFSET + RESUME_BUTTON_SIZE_Y / 2;

        pauseButtonLeft = Width - PAUSE_BUTTON_SIZE_X - PAUSE_BUTTON_BOUNDS_OFFSET;
        pauseButtonRight = Width - PAUSE_BUTTON_BOUNDS_OFFSET;
        pauseButtonTop = PAUSE_BUTTON_BOUNDS_OFFSET;
        pauseButtonBottom = PAUSE_BUTTON_SIZE_Y + PAUSE_BUTTON_BOUNDS_OFFSET;
    }

    public override bool OnTouchEvent(MotionEvent? e)
    {
        if (e == null)
        {
            return false;
        }

        if (!gameOver && !pause)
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

            if (e?.Action == MotionEventActions.Down)
            {
                float touchX = e.GetX();
                float touchY = e.GetY();

                if (touchX > pauseButtonLeft && touchX < pauseButtonRight &&
                    touchY > pauseButtonTop && touchY < pauseButtonBottom)
                {
                    Pause();
                }
            }
        }
        else
        {
            if (e?.Action == MotionEventActions.Down)
            {
                float touchX = e.GetX();
                float touchY = e.GetY();

                if (gameOver)
                {
                    if (touchX > restartButtonLeft && touchX < restartButtonRight &&
                        touchY > restartButtonTop && touchY < restartButtonBottom)
                    {
                        playerX = Width / 2;
                        playerY = Height / 2;
                        velocityX = 0;
                        velocityY = 0;
                        playerRadius = 60f;
                        playerSpeed = 300f;
                        playerDeathBlink = false;

                        enemyX = 0;
                        enemyY = 0;
                        enemyRadius = 70f;
                        enemySpeed = 150f;

                        coinsCollected = 0;
                        roundTime = 0f;
                        coinAvaible = false;
                        gameOver = false;
                    }
                }
                else if (pause)
                {
                    if (touchX > resumeButtonLeft && touchX < resumeButtonRight &&
                        touchY > resumeButtonTop && touchY < resumeButtonBottom)
                    {
                        Resume();
                    }
                }
            }
        }

        return true;
    }

    protected override void OnDraw(Canvas canvas)
    {
        base.OnDraw(canvas);

        paint.Color = new Color(255, 255, 255);

        if (playerSprite != null && !playerDeathBlink)
        {
            glowPaint.SetShader(new RadialGradient(playerX, playerY, playerRadius + playerGlowSize, rainbow, Color.Transparent, Shader.TileMode.Clamp!));
            canvas.DrawCircle(playerX, playerY, playerRadius + playerGlowSize, glowPaint);

            var rect = new RectF(playerX - playerRadius, playerY - playerRadius, playerX + playerRadius, playerY + playerRadius);
            canvas.DrawBitmap(playerSprite, null, rect, paint);
        }

        if (enemySprite != null)
        {
            glowPaint.SetShader(new RadialGradient(enemyX, enemyY, enemyRadius + 30, new Color(170, 0, 0), Color.Transparent, Shader.TileMode.Clamp!));
            canvas.DrawCircle(enemyX, enemyY, enemyRadius + 30, glowPaint);

            var rect = new RectF(enemyX - enemyRadius, enemyY - enemyRadius, enemyX + enemyRadius, enemyY + enemyRadius);
            canvas.DrawBitmap(enemySprite, null, rect, paint);
        }

        if (coinSprite != null)
        {
            var rect = new RectF(currentCoinX - coinRadius * coinWidthScale, currentCoinY - coinRadius, currentCoinX + coinRadius * coinWidthScale, currentCoinY + coinRadius);
            canvas.DrawBitmap(coinSprite, null, rect, paint);
        }

        paint.Color = new Color(255, 255, 255);
        paint.TextAlign = Paint.Align.Left;
        canvas.DrawText($"Coins collected: {coinsCollected}", 10, 10 - paint.Ascent(), paint);
        paint.Color = new Color(255, 255, 255);
        paint.TextAlign = Paint.Align.Left;
        canvas.DrawText($"Time: {(int)roundTime}s", 10, 80 - paint.Ascent(), paint);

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

        if (pause)
        {
            paint.Color = new Color(0, 0, 0, 200);
            canvas.DrawRect(0, 0, Width, Height, paint);
            paint.Color = new Color(255, 255, 255);
            paint.TextAlign = Paint.Align.Center;
            canvas.DrawText("Pause...", Width / 2, Height / 2 + paint.Ascent(), paint);
            paint.Color = new Color(0, 51, 179);
            canvas.DrawRoundRect(resumeButtonLeft, resumeButtonTop, resumeButtonRight, resumeButtonBottom, 50, 50, paint);
            paint.Color = new Color(255, 255, 255);
            var resumeButtonTextBounds = new Rect();
            paint.GetTextBounds("Resume", 0, "Resume".Length, resumeButtonTextBounds);
            canvas.DrawText("Resume", Width / 2, Height / 2 + RESUME_BUTTON_CENTER_OFFSET + resumeButtonTextBounds.Height() / 2, paint);
        }

        if (!gameOver && !pause)
        {
            paint.Color = new Color(0, 51, 179, 200);
            canvas.DrawRoundRect(pauseButtonLeft, pauseButtonTop, pauseButtonRight, pauseButtonBottom, 50, 50, paint);
            paint.Color = new Color(255, 255, 255);
            paint.TextAlign = Paint.Align.Center;
            float textSizeDefault = paint.TextSize;
            paint.TextSize = 120;
            var pauseButtonTextBounds = new Rect();
            paint.GetTextBounds("| |", 0, "| |".Length, pauseButtonTextBounds);
            canvas.DrawText("| |", Width - PAUSE_BUTTON_BOUNDS_OFFSET - PAUSE_BUTTON_SIZE_X / 2,
                PAUSE_BUTTON_BOUNDS_OFFSET + PAUSE_BUTTON_SIZE_Y / 2 + pauseButtonTextBounds.Height() / 2 - 12, paint);
            paint.TextSize = textSizeDefault;
        }

        GameLoop();
    }

    public void Pause()
    {
        pause = true;
    }

    public void Resume()
    {
        pause = false;
    }

    public void PauseView()
    {
        viewPause = true;
    }

    public void ResumeView()
    {
        viewPause = false;
        lastTime = (float)time.Elapsed.TotalSeconds;
        Invalidate();
    }
}