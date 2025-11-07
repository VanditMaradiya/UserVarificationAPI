using UserVarificationAPI.Model;

namespace UserVarificationAPI.Repository
{
    public interface IRepository
    {
        User? GetUser(string UserName, string PassWord);
        IEnumerable<User> GetAllUser();
    }
}
