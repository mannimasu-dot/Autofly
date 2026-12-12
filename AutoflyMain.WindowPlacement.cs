namespace AutoFly;

public partial class AutoflyMain
{
    /// <summary>Stellt Position, Größe und Maximierung des letzten Laufs wieder her, sofern sie noch auf einem Bildschirm liegen.</summary>
    private void LoadWindowPlacement()
    {
        if (AircraftConfiguration.Current.Load().MainWindow is not { } saved)
            return;

        Rectangle bounds = new(saved.X, saved.Y, Math.Max(saved.Width, MinimumSize.Width), Math.Max(saved.Height, MinimumSize.Height));
        Rectangle titleBar = new(bounds.X, bounds.Y, bounds.Width, 32);
        if (!Screen.AllScreens.Any(screen => screen.WorkingArea.IntersectsWith(titleBar)))
            return;

        StartPosition = FormStartPosition.Manual;
        Bounds = bounds;
        if (saved.Maximized)
            WindowState = FormWindowState.Maximized;
    }

    private void SaveWindowPlacement()
    {
        Rectangle bounds = WindowState == FormWindowState.Normal ? Bounds : RestoreBounds;
        AircraftConfiguration.Current.SaveWindow(new(bounds.X, bounds.Y, bounds.Width, bounds.Height,
            WindowState == FormWindowState.Maximized), chart: false);
    }
}
