namespace MyGardenPlanner2026.Components.Pages.Admin;

/// <summary>
/// Administrationsside (<c>/admin/security-policies</c>) til redigering af de runtime-konfigurerbare
/// sikkerhedspolicies. Siden viser én fane pr. policy og én editor ad gangen. Selve gemningen
/// (step-up, rate limit, service-kald) ligger i editorerne, se
/// <see cref="MyGardenPlanner2026.Components.Domain.Admin.PolicyEditorBase"/>.
/// Siden ejer kun den aktive fane og den fælles statusbesked.
/// </summary>
/// <remarks>
/// Kræver policyen <c>RequirePolicyAdmin</c> og kører med <c>InteractiveServer</c>.
/// </remarks>
public partial class AdminSecurityPolicyPage
{
    private enum AdminTab { JitElevation, ReAuthentication, ReAuthFailureTracker, AdminApiRateLimit, LoginRateLimit, AuditLogExportJob }
    private AdminTab activeTab = AdminTab.JitElevation;
    private string? statusMessage;

    /// <summary>
    /// Skifter til den valgte fane og rydder den fælles statusbesked.
    /// </summary>
    /// <param name="tab">Den fane, der skal vises. Se <see cref="AdminTab"/>.</param>
    /// <remarks>
    /// Returnerer ikke noget (<c>void</c>) og kaster ingen exceptions, hverken eksplicit eller via kaldte metoder.
    /// Skifter siden til en anden fane, afmonteres den forrige editor, og den nye oprettes og indlæser sin policy forfra.
    /// Vælges den allerede aktive fane, ryddes kun statusbeskeden.
    /// </remarks>
    private void SelectTab(AdminTab tab)
    {
        activeTab = tab;
        statusMessage = null;
    }

    /// <summary>
    /// Sætter den fælles statusbesked, der vises øverst på siden. Metoden er målet for
    /// <see cref="MyGardenPlanner2026.Components.Domain.Admin.PolicyEditorBase.OnStatusMessage"/>
    /// i alle seks editors.
    /// </summary>
    /// <param name="message">
    /// Den færdige besked, som den vises: editorens gemt-tekst efterfulgt af " Gemt kl. HH:mm:ss UTC.".
    /// </param>
    /// <remarks>
    /// Returnerer ikke noget (<c>void</c>) og kaster ingen exceptions. Beskeden bliver stående,
    /// til en anden fane vælges, eller en ny besked sættes.
    /// </remarks>
    private void SetStatusMessage(string message) => statusMessage = message;
}