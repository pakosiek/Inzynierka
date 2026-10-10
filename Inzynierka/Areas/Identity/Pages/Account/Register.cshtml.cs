// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.
#nullable disable

using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Text.Encodings.Web;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Inzynierka.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;
using Microsoft.Extensions.Logging;

namespace Inzynierka.Areas.Identity.Pages.Account
{
    public class RegisterModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly IUserStore<ApplicationUser> _userStore;
        private readonly IUserEmailStore<ApplicationUser> _emailStore;
        private readonly ILogger<RegisterModel> _logger;
        private readonly IEmailSender _emailSender;

        public RegisterModel(
            UserManager<ApplicationUser> userManager,
            IUserStore<ApplicationUser> userStore,
            SignInManager<ApplicationUser> signInManager,
            ILogger<RegisterModel> logger,
            IEmailSender emailSender)
        {
            _userManager = userManager;
            _userStore = userStore;
            _emailStore = GetEmailStore();
            _signInManager = signInManager;
            _logger = logger;
            _emailSender = emailSender;
        }

        /// <summary>
        ///     Ten element jest częścią domyślnego interfejsu ASP.NET Core Identity i nie należy używać go bezpośrednio w kodzie.
        ///     Może ulec zmianie lub zostać usunięty w kolejnych wersjach.
        /// </summary>
        [BindProperty]
        public InputModel Input { get; set; }

        /// <summary>
        ///     Ten element jest częścią domyślnego interfejsu ASP.NET Core Identity i nie należy używać go bezpośrednio w kodzie.
        ///     Może ulec zmianie lub zostać usunięty w kolejnych wersjach.
        /// </summary>
        public string ReturnUrl { get; set; }

        /// <summary>
        ///     Ten element jest częścią domyślnego interfejsu ASP.NET Core Identity i nie należy używać go bezpośrednio w kodzie.
        ///     Może ulec zmianie lub zostać usunięty w kolejnych wersjach.
        /// </summary>
        public IList<AuthenticationScheme> ExternalLogins { get; set; }

        /// <summary>
        ///     Ten element jest częścią domyślnego interfejsu ASP.NET Core Identity i nie należy używać go bezpośrednio w kodzie.
        ///     Może ulec zmianie lub zostać usunięty w kolejnych wersjach.
        /// </summary>
        public class InputModel
        {
            [Required(ErrorMessage = "Adres e-mail jest wymagany.")]
            [EmailAddress(ErrorMessage = "Nieprawidłowy adres e-mail.")]
            [Display(Name = "Adres e-mail")]
            public string Email { get; set; }

            [Required(ErrorMessage = "Nazwa użytkownika jest wymagana.")]
            [StringLength(30, ErrorMessage = "{0} musi mieć co najmniej {2} i maksymalnie {1} znaków.", MinimumLength = 3)]
            [Display(Name = "Nazwa użytkownika")]
            public string Pseudonim { get; set; }

            [Required(ErrorMessage = "Hasło jest wymagane.")]
            [StringLength(100, ErrorMessage = "{0} musi mieć co najmniej {2} i maksymalnie {1} znaków.", MinimumLength = 6)]
            [DataType(DataType.Password)]
            [Display(Name = "Hasło")]
            public string Password { get; set; }

            [DataType(DataType.Password)]
            [Display(Name = "Potwierdź hasło")]
            [Compare("Password", ErrorMessage = "Hasło i hasło potwierdzające nie są zgodne.")]
            public string ConfirmPassword { get; set; }
        }


        public async Task OnGetAsync(string returnUrl = null)
        {
            ReturnUrl = returnUrl;
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
        }

        public async Task<IActionResult> OnPostAsync(string returnUrl = null)
        {
            returnUrl ??= Url.Content("~/");
            ExternalLogins = (await _signInManager.GetExternalAuthenticationSchemesAsync()).ToList();
            if (ModelState.IsValid)
            {
                var user = CreateUser();
                user.Pseudonim = Input.Pseudonim;

                await _userStore.SetUserNameAsync(user, Input.Pseudonim, CancellationToken.None);
                await _emailStore.SetEmailAsync(user, Input.Email, CancellationToken.None);
                var result = await _userManager.CreateAsync(user, Input.Password);

                if (result.Succeeded)
                {
                    _logger.LogInformation("Utworzono konto użytkownika z hasłem.");

                    var userId = await _userManager.GetUserIdAsync(user);
                    var code = await _userManager.GenerateEmailConfirmationTokenAsync(user);
                    code = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(code));
                    var callbackUrl = Url.Page(
                        "/Account/ConfirmEmail",
                        pageHandler: null,
                        values: new { area = "Identity", userId = userId, code = code, returnUrl = returnUrl },
                        protocol: Request.Scheme);

                    try
                    {
                        await _emailSender.SendEmailAsync(Input.Email, "Potwierdź adres e-mail",
                            $"Potwierdź konto, klikając <a href='{HtmlEncoder.Default.Encode(callbackUrl)}'>tutaj</a>.");
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Nie udało się wysłać wiadomości potwierdzającej.");
                        await _userManager.DeleteAsync(user);
                        ModelState.AddModelError(string.Empty, "Nie udało się wysłać wiadomości potwierdzającej. Spróbuj ponownie później.");
                        return Page();
                    }

                    if (_userManager.Options.SignIn.RequireConfirmedAccount)
                    {
                        return RedirectToPage("RegisterConfirmation", new { email = Input.Email, returnUrl = returnUrl });
                    }
                    else
                    {
                        await _signInManager.SignInAsync(user, isPersistent: false);
                        return LocalRedirect(returnUrl);
                    }
                }
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            // Jeśli kod dotarł do tego miejsca, rejestracja się nie powiodła. Wyświetl formularz ponownie.
            return Page();
        }

        private ApplicationUser CreateUser()
        {
            try
            {
                return Activator.CreateInstance<ApplicationUser>();
            }
            catch
            {
                throw new InvalidOperationException($"Nie można utworzyć obiektu typu '{nameof(ApplicationUser)}'. " +
                    $"Upewnij się, że '{nameof(ApplicationUser)}' nie jest klasą abstrakcyjną i ma konstruktor bez parametrów albo " +
                    $"zastąp stronę rejestracji w /Areas/Identity/Pages/Account/Register.cshtml");
            }
        }

        private IUserEmailStore<ApplicationUser> GetEmailStore()
        {
            if (!_userManager.SupportsUserEmail)
            {
                throw new NotSupportedException("Domyślny interfejs wymaga magazynu użytkowników obsługującego adresy e-mail.");
            }
            return (IUserEmailStore<ApplicationUser>)_userStore;
        }
    }
}
