using FileAnalyzer.Core.Models;

namespace FileAnalyzer.Core.Authentication
{
    public interface IUserRepository
    {
        User? GetByUsername(string username);

        void Add(User user);
    }
}