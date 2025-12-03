using System;
using PatternsApp.Domain;
using PatternsApp.Infrastructure;
using PatternsApp.Proxies;
using PatternsApp.Security;

namespace PatternsApp.UI;


public static class BookProxyDemo
{
    public static void Run()
    {
        var userContext = new SimpleUserContext();
        var repo = new InMemoryBookRepository();

        IBook book = new BookProxy(1, repo, userContext);

        Console.WriteLine("Попытка прочитать книгу без пользователя:");
        Console.WriteLine(book.ReadContent()); 

        Console.WriteLine();
        Console.WriteLine("Логин гостя:");
        userContext.Login(new User(1, "GuestUser", UserRole.Guest));
        Console.WriteLine(book.ReadContent()); 

        Console.WriteLine();
        Console.WriteLine("Логин зарегистрированного пользователя:");
        userContext.Login(new User(2, "Alice", UserRole.Registered));
        Console.WriteLine(book.ReadContent()); 

        Console.WriteLine();
        Console.WriteLine("Повторное чтение (книга уже загружена, без повторной \"БД\"):");
        Console.WriteLine(book.ReadContent());
    }
}
