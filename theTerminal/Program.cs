MonoGameLibrary.Content.ContentManagerExtensions.StartContentWatcherTask();
// macOS: fullscreen without the Spaces animation, so the switch is instant
// instead of glitching while the window grows. Must be set before the window
// exists; SDL reads it from the native environment, which .NET's
// Environment.SetEnvironmentVariable doesn't change on Unix.
if (System.OperatingSystem.IsMacOS())
    NativeEnvironment.setenv("SDL_VIDEO_MAC_FULLSCREEN_SPACES", "0", 1);

using var game = new theTerminal.Game1();
game.Run();

static class NativeEnvironment
{
    [System.Runtime.InteropServices.DllImport("libc")]
    internal static extern int setenv(string name, string value, int overwrite);
}
