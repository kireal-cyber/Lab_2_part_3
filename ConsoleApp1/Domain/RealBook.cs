using System;
using System.Threading;

namespace PatternsApp.Domain;


public class RealBook : IBook
{
    private readonly int _id;
    private readonly string _title;
    private readonly string _content;

    public RealBook(int id, string title, string content)
    {
        
        Console.WriteLine($"[RealBook] Загрузка данных книги из БД... (Id={id})");
        Thread.Sleep(1000); 

        _id = id;
        _title = title;
        _content = content;
    }

    public string GetTitle() => _title;

    public string ReadContent()
    {
        return _content;
    }
}
