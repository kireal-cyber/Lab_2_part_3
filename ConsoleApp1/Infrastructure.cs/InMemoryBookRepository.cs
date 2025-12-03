using System.Collections.Generic;

namespace PatternsApp.Infrastructure;


public class InMemoryBookRepository : IBookRepository
{
    private readonly Dictionary<int, (string Title, string Content)> _data =
        new()
        {
            { 1, ("1984", "Содержимое первой книги...") },
            { 2, ("Гарри Поттер", "Содержимое другой книги...") }
        };

    public (string title, string content)? GetBookDataById(int id)
    {
        return _data.TryGetValue(id, out var value) ? value : null;
    }
}
