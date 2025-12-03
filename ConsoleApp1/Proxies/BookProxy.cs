using System;
using PatternsApp.Domain;
using PatternsApp.Infrastructure;
using PatternsApp.Security;

namespace PatternsApp.Proxies;


public class BookProxy : IBook
{
    private readonly int _bookId;
    private readonly IBookRepository _repository;
    private readonly IUserContext _userContext;

    private RealBook? _realBook; 

    public BookProxy(int bookId, IBookRepository repository, IUserContext userContext)
    {
        _bookId = bookId;
        _repository = repository;
        _userContext = userContext;
    }

    public string GetTitle()
    {
        
        EnsureRealBookLoadedIfNeeded(requireAccessCheck: false);
        return _realBook?.GetTitle() ?? "Книга не найдена";
    }

    public string ReadContent()
    {
        
        EnsureRealBookLoadedIfNeeded(requireAccessCheck: true);
        return _realBook?.ReadContent() ?? "Нет доступа или книга не найдена";
    }


    private void EnsureRealBookLoadedIfNeeded(bool requireAccessCheck)
    {
        if (_realBook != null) return;

        if (requireAccessCheck && !CheckAccess())
        {
            Console.WriteLine("[BookProxy] Доступ запрещён. Реальная книга не будет загружена.");
            return;
        }

        
        var data = _repository.GetBookDataById(_bookId);
        if (data == null)
        {
            Console.WriteLine("[BookProxy] Книга не найдена в хранилище.");
            return;
        }

        _realBook = new RealBook(_bookId, data.Value.title, data.Value.content);
    }


    private bool CheckAccess()
    {
        var user = _userContext.CurrentUser;
        if (user == null)
        {
            Console.WriteLine("[BookProxy] Нет зарегистрированного пользователя.");
            return false;
        }

        
        if (user.Role == UserRole.Guest)
        {
            Console.WriteLine($"[BookProxy] Пользователь {user} не имеет прав доступа к книге.");
            return false;
        }

        Console.WriteLine($"[BookProxy] Доступ разрешён пользователю {user}.");
        return true;
    }
}
