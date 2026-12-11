namespace MyGardenPlanner2026.Components.Account.Pages;

using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.WebUtilities;
using MyGardenPlanner2026.Core.Entities;
using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;

/// <summary>
/// Kodefil bag siden <c>/Account/Register</c>. Opretter en bruger med e-mail og adgangskode
/// via ASP.NET Core Identity, sender et bekræftelseslink og videresender brugeren.
/// Siden renderes som statisk SSR, og formularen modtages via <c>[SupplyParameterFromForm]</c>.
/// </summary>
public partial class Register
{
    private IEnumerable<IdentityError>? identityErrors;

    [SupplyParameterFromForm]
    private InputModel Input { get; set; } = default!;

    [SupplyParameterFromQuery]
    private string? ReturnUrl { get; set; }

    private string? Message => identityErrors is null ? null : $"Error: {string.Join(", ", identityErrors.Select(error => error.Description))}";

    [LoggerMessage(EventId = 1026, Level = LogLevel.Information, Message = "User created a new account with password.")]
    static partial void UserCreatedAccountWithPassword(ILogger logger);

    protected override void OnInitialized() => Input ??= new();

    /// <summary>
    /// Opretter brugeren ud fra <c>Input</c>: sætter brugernavn og e-mail til den indtastede e-mail,
    /// opretter brugeren med adgangskoden, genererer et e-mailbekræftelsestoken og sender linket
    /// til <c>Account/ConfirmEmail</c>. Afvises oprettelsen, gemmes Identity-fejlene til visning
    /// på siden, og metoden afsluttes uden videresendelse. Er
    /// <c>UserManager.Options.SignIn.RequireConfirmedAccount</c> sand, videresendes til
    /// <c>Account/RegisterConfirmation</c>. Ellers logges brugeren ind (ikke vedvarende) og
    /// videresendes til <c>ReturnUrl</c>.
    /// </summary>
    /// <param name="editContext">Edit-konteksten fra <c>EditForm.OnValidSubmit</c>. Bruges ikke.</param>
    /// <returns>En <see cref="Task"/>, der fuldføres, når oprettelsen og videresendelsen er udført.</returns>
    /// <exception cref="InvalidOperationException">Fra <c>CreateUser</c>, hvis <c>ApplicationUser</c> ikke kan instantieres.</exception>
    /// <exception cref="NotSupportedException">Fra <c>GetEmailStore</c>, hvis brugerlageret ikke understøtter e-mail.</exception>
    /// <exception cref="InvalidCastException">Fra <c>GetEmailStore</c>, hvis <c>IUserStore</c> ikke implementerer <c>IUserEmailStore</c>.</exception>
    /// <exception cref="ArgumentException">Fra <c>IdentityRedirectManager.RedirectTo</c>, hvis <c>ReturnUrl</c> ligger uden for appens base-URI (formentlig, ikke verificeret).</exception>
    /// <remarks>Undtagelser fra <c>UserStore</c>, <c>UserManager</c> og <c>IEmailSender</c> bobler uændret op.</remarks>
    public async Task RegisterUserAsync(EditContext editContext)
    {
        var user = CreateUser();

        await UserStore.SetUserNameAsync(user, Input.Email, CancellationToken.None);
        var emailStore = GetEmailStore();
        await emailStore.SetEmailAsync(user, Input.Email, CancellationToken.None);
        var result = await UserManager.CreateAsync(user, Input.Password);

        if (!result.Succeeded)
        {
            identityErrors = result.Errors;
            return;
        }

        UserCreatedAccountWithPassword(Logger);

        var userId = await UserManager.GetUserIdAsync(user);
        var code = await UserManager.GenerateEmailConfirmationTokenAsync(user);
        code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
        var callbackUrl = NavigationManager.GetUriWithQueryParameters(
            NavigationManager.ToAbsoluteUri("Account/ConfirmEmail").AbsoluteUri,
            new Dictionary<string, object?> { ["userId"] = userId, ["code"] = code, ["returnUrl"] = ReturnUrl });

        await EmailSender.SendConfirmationLinkAsync(user, Input.Email, HtmlEncoder.Default.Encode(callbackUrl));

        if (UserManager.Options.SignIn.RequireConfirmedAccount)
        {
            RedirectManager.RedirectTo(
                "Account/RegisterConfirmation",
                new() { ["email"] = Input.Email, ["returnUrl"] = ReturnUrl });
        }
        else
        {
            await SignInManager.SignInAsync(user, isPersistent: false);
            RedirectManager.RedirectTo(ReturnUrl);
        }
    }

    /// <summary>
    /// Opretter en ny, tom <see cref="ApplicationUser"/> med <see cref="Activator.CreateInstance{T}"/>.
    /// </summary>
    /// <returns>En ny <see cref="ApplicationUser"/>-instans.</returns>
    /// <exception cref="InvalidOperationException">
    /// Hvis <see cref="ApplicationUser"/> ikke kan instantieres (abstrakt eller uden parameterløs konstruktør).
    /// Den oprindelige undtagelse medtages ikke som <c>InnerException</c>.
    /// </exception>
    private ApplicationUser CreateUser()
    {
        try
        {
            return Activator.CreateInstance<ApplicationUser>();
        }
        catch
        {
            throw new InvalidOperationException($"Can't create an instance of '{nameof(ApplicationUser)}'. " +
                $"Ensure that '{nameof(ApplicationUser)}' is not an abstract class and has a parameterless constructor.");
        }
    }

    /// <summary>
    /// Henter den injicerede <c>IUserStore</c> som <see cref="IUserEmailStore{TUser}"/>.
    /// </summary>
    /// <returns>Brugerlageret som <see cref="IUserEmailStore{TUser}"/>.</returns>
    /// <exception cref="NotSupportedException">Hvis <c>UserManager.SupportsUserEmail</c> er falsk.</exception>
    /// <exception cref="InvalidCastException">Hvis <c>UserStore</c> ikke implementerer <see cref="IUserEmailStore{TUser}"/>.</exception>
    private IUserEmailStore<ApplicationUser> GetEmailStore() => !UserManager.SupportsUserEmail
            ? throw new NotSupportedException("The default UI requires a user store with email support.")
            : (IUserEmailStore<ApplicationUser>)UserStore;

    /// <summary>
    /// Formularmodel for oprettelse af bruger. Valideringsbeskederne er danske (<c>AccountMessages</c>).
    /// </summary>
    private sealed class InputModel
    {
        /// <summary>Brugerens e-mail, bruges også som brugernavn. Påkrævet og skal være en gyldig e-mailadresse.</summary>
        [Required(ErrorMessage = AccountMessages.FieldRequired)]
        [EmailAddress(ErrorMessage = AccountMessages.InvalidEmail)]
        [Display(Name = "E-mail")]
        public string Email { get; set; } = "";

        /// <summary>Den valgte adgangskode. Påkrævet, 6-100 tegn. Identitys egen adgangskodepolitik gælder desuden ved oprettelsen.</summary>
        [Required(ErrorMessage = AccountMessages.FieldRequired)]
        [StringLength(100, ErrorMessage = AccountMessages.PasswordsLength, MinimumLength = 6)]
        [DataType(DataType.Password)]
        [Display(Name = "Adgangskode")]
        public string Password { get; set; } = "";

        /// <summary>Gentagelse af adgangskoden. Skal være identisk med <see cref="Password"/>.</summary>
        [DataType(DataType.Password)]
        [Display(Name = "Bekræft adgangskode")]
        [Compare(nameof(Password), ErrorMessage = AccountMessages.PasswordsDoNotMatch)]
        public string ConfirmPassword { get; set; } = "";
    }
}