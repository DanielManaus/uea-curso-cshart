namespace LivrariaOnline.Domain.Entities;

public class User
{
    private User()
    {
    }

    public User(string name, string email, string passwordHash, string role = "Customer")
    {
        Name = name;
        Email = email;
        PasswordHash = passwordHash;
        Role = role;
        CreatedAt = DateTime.UtcNow;

        Validate();
    }

    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public string Role { get; private set; } = "Customer";
    public DateTime CreatedAt { get; private set; }

    public void Validate()
    {
        if (string.IsNullOrWhiteSpace(Name))
        {
            throw new ArgumentException("O nome do usuario e obrigatorio.");
        }

        if (string.IsNullOrWhiteSpace(Email))
        {
            throw new ArgumentException("O email do usuario e obrigatorio.");
        }

        if (string.IsNullOrWhiteSpace(PasswordHash))
        {
            throw new ArgumentException("A senha criptografada e obrigatoria.");
        }
    }
}
