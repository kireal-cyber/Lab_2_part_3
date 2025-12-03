using PatternsApp.Domain;

namespace PatternsApp.Security;


public interface IUserContext
{
    User? CurrentUser { get; }
}
