namespace MyGardenPlanner2026.Components.Layout;

/// <summary>
/// Topbar til offentlige sider med logo, navigationslinks og knapper til login og oprettelse.
/// Under 940 px åbnes navigationen i en <see cref="NavDrawer"/>.
/// Kører med render mode InteractiveServer.
/// </summary>
public partial class PublicHeader
{
    private bool isMobileMenuOpen;

    private void ToggleMobileMenu() => isMobileMenuOpen = !isMobileMenuOpen;

    private void CloseMobileMenu() => isMobileMenuOpen = false;
}