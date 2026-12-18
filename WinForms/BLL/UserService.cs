using WinForms.DAL;
using WinForms.Models;

namespace WinForms.BLL
{
    public class UserService
    {
        private readonly UserDAL _dal = new UserDAL();

        // Creates the starter accounts from your console version, only if the table is empty
        public void SeedDefaultsIfEmpty()
        {
            if (_dal.Count() > 0)
                return;

            _dal.Insert("karys", PasswordHasher.Hash("1234"));
            _dal.Insert("cellar", PasswordHasher.Hash("abcd"));
        }

        public bool Login(string username, string password)
        {
            UserAccount? user = _dal.GetByUsername(username.Trim());
            return user != null && user.PasswordHash == PasswordHasher.Hash(password);
        }

        public void SignUp(string username, string password)
        {
            username = (username ?? "").Trim();
            password ??= "";

            if (username.Length == 0 || password.Length == 0)
                throw new BusinessRuleException("Username and password cannot be empty.");
            if (username.Length > 50)
                throw new BusinessRuleException("Username must be 50 characters or fewer.");
            if (password.Length < 4)
                throw new BusinessRuleException("Password must be at least 4 characters.");
            if (_dal.GetByUsername(username) != null)
                throw new BusinessRuleException("That username is already taken.");

            _dal.Insert(username, PasswordHasher.Hash(password));
        }
    }
}