using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Graphics;

namespace Intersect.Client.Android;

/// <summary>
/// Minimal Android host used to validate the MonoGame Android toolchain.
/// The Intersect client core is intentionally not referenced until its
/// DesktopGL/SDL dependencies have been separated behind platform services.
/// </summary>
internal sealed class MobileBootstrapGame : Game
{
    private readonly GraphicsDeviceManager _graphics;

    public MobileBootstrapGame()
    {
        _graphics = new GraphicsDeviceManager(this)
        {
            SynchronizeWithVerticalRetrace = true
        };

        IsMouseVisible = false;
        Window.Title = "Intersect Mobile - Android bootstrap";
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(new Color(18, 24, 32));
        base.Draw(gameTime);
    }
}
