using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using WinFormsApp2.Data;
using WinFormsApp2.Models;

namespace WinFormsApp2.Services
{
    /// <summary>
    /// Account registration used by the register form.
    /// Keeps database writes out of the form code.
    /// </summary>
    public static class AccountService
    {
        public const string DuplicateUsernameMessage = "Username already exists";

        /// <summary>
        /// Creates the account. The duplicate check and the insert run in one transaction.
        /// A duplicate username throws <see cref="ValidationException"/> with the same
        /// friendly message, also when a unique-key race (SQL 2601/2627) is lost.
        /// </summary>
        public static void Register(string username, string password)
        {
            using var ctx = DatabaseService.CreateContext();
            using var tx = ctx.Database.BeginTransaction();
            try
            {
                if (ctx.Accounts.Any(a => a.Username == username))
                    throw new ValidationException(DuplicateUsernameMessage);

                ctx.Accounts.Add(new Account
                {
                    Username = username,
                    Password = BCrypt.Net.BCrypt.HashPassword(password)
                });
                ctx.SaveChanges();
                tx.Commit();
            }
            catch (DbUpdateException ex) when (IsUniqueKeyViolation(ex))
            {
                tx.Rollback();
                throw new ValidationException(DuplicateUsernameMessage);
            }
            catch
            {
                tx.Rollback();
                throw;
            }
        }

        private static bool IsUniqueKeyViolation(DbUpdateException ex) =>
            ex.InnerException is SqlException sql && (sql.Number == 2601 || sql.Number == 2627);
    }
}
