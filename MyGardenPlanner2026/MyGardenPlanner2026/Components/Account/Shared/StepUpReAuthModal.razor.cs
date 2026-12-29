namespace MyGardenPlanner2026.Components.Account.Shared;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Identity;
using MyGardenPlanner2026.Components.Foundation;
using MyGardenPlanner2026.Core.Contracts.Admin;
using MyGardenPlanner2026.Core.Contracts.Common;
using MyGardenPlanner2026.Core.Entities;
using System.ComponentModel.DataAnnotations;

/// <summary>
/// Interaktiv step-up re-autentificerings-modal. Forudsætter at forælderen allerede
/// kører i InteractiveServer (arver rendermode — sætter ikke selv @rendermode, jf.
/// static-to-interactive boundary-reglen). Bruger AuthenticationState (ikke HttpContext),
/// da HttpContext ikke er pålideligt tilgængeligt inde i en etableret circuit.
/// </summary>
public partial class StepUpReAuthModal : IAsyncDisposable
{
    [Inject]
    private IFocusTrapService FocusTrapService { get; set; } = default!;

    [Inject]
    private UserManager<ApplicationUser> UserManager { get; set; } = default!;

    [Inject]
    private IReAuthenticationService ReAuthenticationService { get; set; } = default!;

    [Inject]
    private IReAuthFailureTracker ReAuthFailureTracker { get; set; } = default!;

    [Inject]
    private ICurrentUserAccessor CurrentUserAccessor { get; set; } = default!;

    [Inject]
    private ILogger<StepUpReAuthModal> Logger { get; set; } = default!;

    [CascadingParameter]
    private Task<AuthenticationState>? AuthenticationStateTask { get; set; }

    /// <summary>Om modalen vises. Standard er <c>false</c>.</summary>
    [Parameter] public bool IsOpen { get; set; }

    /// <summary>Udløses, når brugeren annullerer med knappen eller Esc.</summary>
    [Parameter] public EventCallback OnCancel { get; set; }

    /// <summary>Udløses, når brugeren har gennemført re-autentificeringen.</summary>
    [Parameter] public EventCallback OnReAuthenticated { get; set; }

    [LoggerMessage(EventId = 1035, Level = LogLevel.Warning, Message = "Forkert adgangskode angivet under step-up re-autentificering for bruger '{UserId}'.")]
    static partial void WrongPasswordAttempt(ILogger logger, string UserId);

    [LoggerMessage(EventId = 1036, Level = LogLevel.Warning, Message = "Ugyldig godkendelseskode angivet under step-up re-autentificering for bruger '{UserId}'.")]
    static partial void InvalidTwoFactorCodeAttempt(ILogger logger, string UserId);

    [LoggerMessage(EventId = 1037, Level = LogLevel.Information, Message = "Bruger '{UserId}' gennemførte step-up re-autentificering.")]
    static partial void ReAuthenticationSucceeded(ILogger logger, string UserId);

    [LoggerMessage(EventId = 1038, Level = LogLevel.Warning, Message = "Kunne ikke bestemme den aktuelle bruger under step-up re-autentificering.")]
    static partial void CurrentUserCouldNotBeResolved(ILogger logger);

    private InputModel Input { get; set; } = new();
    private ApplicationUser? currentUser;
    private string? errorMessage;
    private bool isVerifying;
    private bool requiresTwoFactor;
    private bool wasOpen;
    private ElementReference dialogElement;
    private FocusTrapScope? focusTrapScope;

    private FocusTrapScope FocusTrap => focusTrapScope ??= new FocusTrapScope(FocusTrapService);

    /// <summary>Indlæser brugerens 2FA-status, når modalen åbnes, og nulstiller formularen, når den lukkes. Ingen parametre.</summary>
    /// <returns>En task, der afsluttes, når tilstanden er opdateret.</returns>
    /// <exception cref="NotSupportedException">User store understøtter ikke 2FA.</exception>
    /// <exception cref="ObjectDisposedException">UserManager er disposed.</exception>
    /// <exception cref="Exception">Fejl fra authentication state eller datalageret sendes videre.</exception>
    protected override async Task OnParametersSetAsync()
    {
        if (IsOpen && !wasOpen)
        {
            await LoadCurrentUserStateAsync();
        }
        else if (!IsOpen && wasOpen)
        {
            ResetForm();
        }

        wasOpen = IsOpen;
    }

    /// <summary>Finder den aktuelle bruger og om brugeren kræver 2FA. Ingen parametre.</summary>
    /// <returns>En task, der afsluttes, når brugerens tilstand er indlæst.</returns>
    /// <exception cref="NotSupportedException">User store understøtter ikke 2FA.</exception>
    /// <exception cref="ObjectDisposedException">UserManager er disposed.</exception>
    /// <exception cref="Exception">Fejl fra authentication state eller datalageret sendes videre.</exception>
    private async Task LoadCurrentUserStateAsync()
    {
        requiresTwoFactor = false;
        currentUser = null;

        if (AuthenticationStateTask is null)
        {
            return;
        }

        var authState = await AuthenticationStateTask;
        currentUser = await UserManager.GetUserAsync(authState.User);

        if (currentUser is not null)
        {
            requiresTwoFactor = await UserManager.GetTwoFactorEnabledAsync(currentUser);
        }
    }

    /// <summary>
    /// Verificerer adgangskode og evt. TOTP-kode. Ved succes markeres re-auth, fejltælleren ryddes,
    /// og <see cref="OnReAuthenticated"/> udløses. Ingen parametre.
    /// </summary>
    /// <returns>En task, der afsluttes, når verifikationen er behandlet.</returns>
    /// <exception cref="NotSupportedException">User store understøtter ikke adgangskode eller 2FA.</exception>
    /// <exception cref="Microsoft.EntityFrameworkCore.DbUpdateException">Fejlede forsøg kan ikke gemmes eller ryddes.</exception>
    /// <exception cref="OperationCanceledException">Et datakald annulleres.</exception>
    /// <exception cref="Exception">Fejl fra sikkerhedsalarmen eller <see cref="OnReAuthenticated"/> sendes videre.</exception>
    private async Task VerifyAsync()
    {
        errorMessage = null;

        if (currentUser is null)
        {
            errorMessage = "Error: Kunne ikke bestemme den aktuelle bruger.";
            CurrentUserCouldNotBeResolved(Logger);
            return;
        }

        isVerifying = true;
        try
        {
            if (!await UserManager.CheckPasswordAsync(currentUser, Input.Password))
            {
                errorMessage = "Error: Forkert adgangskode.";
                WrongPasswordAttempt(Logger, currentUser.Id);
                await RecordFailureAsync();
                return;
            }

            if (requiresTwoFactor)
            {
                if (string.IsNullOrWhiteSpace(Input.TwoFactorCode))
                {
                    errorMessage = "Error: Indtast venligst din godkendelseskode.";
                    return;
                }

                var code = Input.TwoFactorCode.Replace(" ", string.Empty).Replace("-", string.Empty);
                var isCodeValid = await UserManager.VerifyTwoFactorTokenAsync(
                    currentUser, UserManager.Options.Tokens.AuthenticatorTokenProvider, code);

                if (!isCodeValid)
                {
                    errorMessage = "Error: Ugyldig godkendelseskode.";
                    InvalidTwoFactorCodeAttempt(Logger, currentUser.Id);
                    await RecordFailureAsync();
                    return;
                }
            }

            ReAuthenticationService.MarkReAuthenticated();
            await ReAuthFailureTracker.ClearFailuresAsync(currentUser.Id);
            ReAuthenticationSucceeded(Logger, currentUser.Id);
            ResetForm();
            await OnReAuthenticated.InvokeAsync();
        }
        finally
        {
            isVerifying = false;
        }
    }

    /// <summary>Registrerer et fejlet forsøg med brugerens IP-adresse. Gør intet uden en bruger. Ingen parametre.</summary>
    /// <returns>En task, der afsluttes, når forsøget er registreret.</returns>
    /// <exception cref="Microsoft.EntityFrameworkCore.DbUpdateException">Forsøget kan ikke gemmes.</exception>
    /// <exception cref="OperationCanceledException">Et datakald annulleres.</exception>
    /// <exception cref="Exception">Fejl fra sikkerhedsalarmen sendes videre.</exception>
    private async Task RecordFailureAsync()
    {
        if (currentUser is null)
        {
            return;
        }

        var ip = CurrentUserAccessor.GetCurrent().IpAddress;
        await ReAuthFailureTracker.RecordFailureAsync(currentUser.Id, ip);
    }

    /// <summary>Nulstiller formularen og udløser <see cref="OnCancel"/>. Ingen parametre.</summary>
    /// <returns>En task, der afsluttes, når <see cref="OnCancel"/> er behandlet.</returns>
    /// <exception cref="Exception">Undtagelser fra forælderens <see cref="OnCancel"/>-handler sendes videre.</exception>
    private Task CancelAsync()
    {
        ResetForm();
        return OnCancel.InvokeAsync();
    }

    /// <summary>Rydder indtastede værdier og fejlbesked. Ingen parametre, returværdi eller exceptions.</summary>
    private void ResetForm()
    {
        Input = new InputModel();
        errorMessage = null;
    }

    /// <summary>Aktiverer eller frigiver fokus-trap'et, så det følger <see cref="IsOpen"/>.</summary>
    /// <param name="firstRender">Om det er første render. Bruges ikke.</param>
    /// <returns>En task, der afsluttes, når fokus-trap'et er synkroniseret.</returns>
    /// <exception cref="Microsoft.JSInterop.JSException">JavaScript-kaldet fejler.</exception>
    /// <exception cref="Microsoft.JSInterop.JSDisconnectedException">Forbindelsen afbrydes under aktivering.</exception>
    /// <exception cref="TaskCanceledException">JavaScript-kaldet får timeout.</exception>
    /// <exception cref="ObjectDisposedException">Fokus-trap-servicen er disposed.</exception>
    protected override Task OnAfterRenderAsync(bool firstRender) =>
            FocusTrap.SyncAsync(IsOpen, dialogElement);

    /// <summary>Frigiver et eventuelt aktivt fokus-trap. Ingen parametre.</summary>
    /// <returns>En task, der afsluttes, når ressourcerne er frigivet.</returns>
    /// <exception cref="Microsoft.JSInterop.JSException">JavaScript-kaldet fejler.</exception>
    /// <exception cref="TaskCanceledException">JavaScript-kaldet får timeout.</exception>
    /// <exception cref="ObjectDisposedException">JS-modulet er allerede disposed.</exception>
    public async ValueTask DisposeAsync()
    {
        if (focusTrapScope is not null)
        {
            await focusTrapScope.DisposeAsync();
        }

        GC.SuppressFinalize(this);
    }

    /// <summary>Annullerer ved Esc, medmindre en verifikation er i gang.</summary>
    /// <param name="e">Tastaturhændelsen.</param>
    /// <returns>En task, der afsluttes, når tasten er behandlet.</returns>
    /// <exception cref="Exception">Undtagelser fra forælderens <see cref="OnCancel"/>-handler sendes videre.</exception>
    private async Task HandleKeyDownAsync(KeyboardEventArgs e)
    {
        if (e.Key == "Escape" && !isVerifying)
        {
            await CancelAsync();
        }
    }

    /// <summary>Formularmodel for re-autentificeringen.</summary>
    private sealed class InputModel
    {
        /// <summary>Brugerens adgangskode. Påkrævet.</summary>
        [Required(ErrorMessage = "Adgangskode er påkrævet.")]
        public string Password { get; set; } = "";

        /// <summary>Kode fra godkender-appen. Bruges kun ved 2FA; mellemrum og bindestreger fjernes.</summary>
        public string? TwoFactorCode { get; set; }
    }
}