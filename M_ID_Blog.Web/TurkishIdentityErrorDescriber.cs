using Microsoft.AspNetCore.Identity;

namespace M_ID_Blog.Web
{
    public class TurkishIdentityErrorDescriber : IdentityErrorDescriber
    {
        private static IdentityError Error(string code, string description) => new() { Code = code, Description = description };

        public override IdentityError DuplicateEmail(string email) => Error(nameof(DuplicateEmail), "Bu e-posta ile kayıtlı bir hesap var.");
        // The user name is the e-mail address, so a second message would only repeat the first.
        public override IdentityError DuplicateUserName(string userName) => Error(nameof(DuplicateUserName), "Bu e-posta ile kayıtlı bir hesap var.");
        public override IdentityError PasswordTooShort(int length) => Error(nameof(PasswordTooShort), $"Parola en az {length} karakter olmalı.");
        public override IdentityError PasswordRequiresDigit() => Error(nameof(PasswordRequiresDigit), "Parolada en az bir rakam olmalı.");
    }
}
