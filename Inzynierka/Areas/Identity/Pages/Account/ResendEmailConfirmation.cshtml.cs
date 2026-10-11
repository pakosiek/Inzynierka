using System.ComponentModel.DataAnnotations;
using System.Text;
using System.Text.Encodings.Web;
using Inzynierka.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.UI.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.WebUtilities;

namespace Inzynierka.Areas.Identity.Pages.Account;

public class ResendEmailConfirmationModel : PageModel
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly IEmailSender _emailSender;
    private readonly ILogger<ResendEmailConfirmationModel> _logger;

    public ResendEmailConfirmationModel(
        UserManager<ApplicationUser> userManager,
        IEmailSender emailSender,
        ILogger<ResendEmailConfirmationModel> logger)
    {
        _userManager = userManager;
        _emailSender = emailSender;
        _logger = logger;
    }

    [BindProperty]
    public InputModel Input { get; set; } = new();

    public class InputModel
    {
        [Required(ErrorMessage = "Podaj adres e-mail.")]
        [EmailAddress(ErrorMessage = "Podaj prawidłowy adres e-mail.")]
        [Display(Name = "Adres e-mail")]
        public string Email { get; set; } = string.Empty;
    }

    public void OnGet() { }

    public async Task<IActionResult> OnPostAsync()
    {
        if (!ModelState.IsValid)
            return Page();

        var user = await _userManager.FindByEmailAsync(Input.Email);
        if (user != null && !await _userManager.IsEmailConfirmedAsync(user))
        {
            var userId = await _userManager.GetUserIdAsync(user);
            var token = await _userManager.GenerateEmailConfirmationTokenAsync(user);
            token = WebEncoders.Base64UrlEncode(Encoding.UTF8.GetBytes(token));
            var callbackUrl = Url.Page(
                "/Account/ConfirmEmail",
                pageHandler: null,
                values: new { area = "Identity", userId, code = token },
                protocol: Request.Scheme);

            try
            {
                await _emailSender.SendEmailAsync(
                    Input.Email,
                    "Potwierdź adres e-mail",
                    $"Aby potwierdzić adres e-mail, kliknij <a href='{HtmlEncoder.Default.Encode(callbackUrl!)}'>ten link</a>.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Nie udało się ponownie wysłać wiadomości potwierdzającej.");
                ModelState.AddModelError(string.Empty, "Nie udało się wysłać wiadomości. Spróbuj ponownie później.");
                return Page();
            }
        }

        return RedirectToPage("./ResendEmailConfirmationConfirmation");
    }
}
