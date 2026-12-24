namespace MyGardenPlanner2026.Components.Layout;

/// <summary>
/// Layout til app-sider med desktop-sidebar, mobil topbar, "Spring til hovedindhold"-link og
/// off-canvas menu (<c>AppNavDrawer</c>). Sidens indhold vises gennem <c>OnboardingGate</c>.
/// </summary>
/// <remarks>
/// Layoutet har ingen egen render mode. En sides <c>@rendermode</c> gælder ikke for layoutet.
/// </remarks>
public partial class AppShell
{
    private bool isMobileMenuOpen;

    private void ToggleMobileMenu() => isMobileMenuOpen = !isMobileMenuOpen;

    private void CloseMobileMenu() => isMobileMenuOpen = false;
}