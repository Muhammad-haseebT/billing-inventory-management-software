using WinFormsApp2.Data;
using WinFormsApp2.Models;

namespace WinFormsApp2
{
    /// <summary>
    /// Account lookup and registration used by the login and register forms.
    /// Keeps database writes out of the form code.
    /// </summary>
    internal static class AccountService
    {
        public static bool UsernameExists(string username)
        {
            using var ctx = DatabaseService.CreateContext();
            return ctx.Accounts.Any(a => a.Username == username);
        }

        /// <summary>
        /// Creates the account. Returns false when the username already exists.
        /// </summary>
        public static bool Register(string username, string password)
        {
            using var ctx = DatabaseService.CreateContext();

            if (ctx.Accounts.Any(a => a.Username == username))
                return false;

            ctx.Accounts.Add(new Account
            {
                Username = username,
                Password = BCrypt.Net.BCrypt.HashPassword(password)
            });
            ctx.SaveChanges();
            return true;
        }
    }
}
