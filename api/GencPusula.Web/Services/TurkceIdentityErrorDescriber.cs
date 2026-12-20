using Microsoft.AspNetCore.Identity;

namespace GencPusula.Web.Services
{
    public class TurkceIdentityErrorDescriber : IdentityErrorDescriber
    {
        private static IdentityError Hata(string kod, string aciklama) =>
            new() { Code = kod, Description = aciklama };

        public override IdentityError DefaultError() =>
            Hata(nameof(DefaultError), "Bilinmeyen bir hata oluştu.");

        public override IdentityError ConcurrencyFailure() =>
            Hata(nameof(ConcurrencyFailure), "Eşzamanlılık hatası oluştu; lütfen işlemi tekrar deneyin.");

        public override IdentityError PasswordMismatch() =>
            Hata(nameof(PasswordMismatch), "Parola hatalı.");

        public override IdentityError InvalidToken() =>
            Hata(nameof(InvalidToken), "Geçersiz doğrulama kodu.");

        public override IdentityError LoginAlreadyAssociated() =>
            Hata(nameof(LoginAlreadyAssociated), "Bu harici giriş zaten başka bir kullanıcıyla ilişkilendirilmiş.");

        public override IdentityError InvalidUserName(string? userName) =>
            Hata(nameof(InvalidUserName), $"'{userName}' kullanıcı adı geçersiz.");

        public override IdentityError InvalidEmail(string? email) =>
            Hata(nameof(InvalidEmail), $"'{email}' geçerli bir e-posta adresi değil.");

        public override IdentityError DuplicateUserName(string userName) =>
            Hata(nameof(DuplicateUserName), $"'{userName}' e-posta adresi zaten kayıtlı.");

        public override IdentityError DuplicateEmail(string email) =>
            Hata(nameof(DuplicateEmail), $"'{email}' e-posta adresi zaten kullanımda.");

        public override IdentityError PasswordTooShort(int length) =>
            Hata(nameof(PasswordTooShort), $"Parola en az {length} karakter olmalıdır.");

        public override IdentityError PasswordRequiresNonAlphanumeric() =>
            Hata(nameof(PasswordRequiresNonAlphanumeric), "Parola en az bir özel karakter içermelidir.");

        public override IdentityError PasswordRequiresDigit() =>
            Hata(nameof(PasswordRequiresDigit), "Parola en az bir rakam (0-9) içermelidir.");

        public override IdentityError PasswordRequiresLower() =>
            Hata(nameof(PasswordRequiresLower), "Parola en az bir küçük harf ('a'-'z') içermelidir.");

        public override IdentityError PasswordRequiresUpper() =>
            Hata(nameof(PasswordRequiresUpper), "Parola en az bir büyük harf ('A'-'Z') içermelidir.");

        public override IdentityError PasswordRequiresUniqueChars(int uniqueChars) =>
            Hata(nameof(PasswordRequiresUniqueChars), $"Parola en az {uniqueChars} farklı karakter içermelidir.");
    }
}
