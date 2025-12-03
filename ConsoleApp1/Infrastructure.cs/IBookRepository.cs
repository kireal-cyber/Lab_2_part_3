using PatternsApp.Domain;

namespace PatternsApp.Infrastructure;


public interface IBookRepository
{
    (string title, string content)? GetBookDataById(int id);
}
