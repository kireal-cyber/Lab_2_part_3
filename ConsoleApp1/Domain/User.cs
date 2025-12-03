namespace PatternsApp.Domain;

public class User
{
    public int Id { get; }
    public string Name { get; }
    public UserRole Role { get; }

    public User(int id, string name, UserRole role)
    {
        Id = id;
        Name = name;
        Role = role;
    }

    public override string ToString() => $"{Name} ({Role})";
}
