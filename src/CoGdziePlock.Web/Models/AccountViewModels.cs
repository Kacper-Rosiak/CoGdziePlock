using System.ComponentModel.DataAnnotations;

namespace CoGdziePlock.Web.Models
{
    // Dane formularza logowania
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Podaj adres e-mail.")]
        [EmailAddress(ErrorMessage = "Podaj poprawny adres e-mail.")]
        [Display(Name = "Adres e-mail:")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Podaj hasło.")]
        [DataType(DataType.Password)]
        [Display(Name = "Hasło:")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Zapamiętaj mnie")]
        public bool RememberMe { get; set; }

        public string? ReturnUrl { get; set; }
    }

    // Dane formularza rejestracji
    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Podaj imię.")]
        [MaxLength(30, ErrorMessage = "Imię nie może być dłuższe niż 30 znaków.")]
        [Display(Name = "Imię:")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Podaj nazwisko.")]
        [MaxLength(50, ErrorMessage = "Nazwisko nie może być dłuższe niż 50 znaków.")]
        [Display(Name = "Nazwisko:")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Podaj adres e-mail.")]
        [EmailAddress(ErrorMessage = "Podaj poprawny adres e-mail.")]
        [Display(Name = "Adres e-mail:")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Podaj hasło.")]
        [StringLength(100, MinimumLength = 8, ErrorMessage = "Hasło musi mieć co najmniej 8 znaków.")]
        [DataType(DataType.Password)]
        [Display(Name = "Hasło:")]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Powtórz hasło.")]
        [Compare("Password", ErrorMessage = "Hasła nie są identyczne.")]
        [DataType(DataType.Password)]
        [Display(Name = "Powtórz hasło:")]
        public string ConfirmPassword { get; set; } = string.Empty;

        // czy checkbox jest zaznaczony, sprawdzamy w kontrolerze (AccountController.Register)
        [Display(Name = "Akceptuję regulamin i politykę prywatności")]
        public bool AcceptTerms { get; set; }
    }
}
