using AddressManager.Models;
using System.Security.Cryptography;
using System.Text;

namespace AddressManager.Data;

public static class DbSeeder
{
    public static void Seed(ApplicationDbContext context)
    {
        if (!context.Users.Any())
        {
            context.Users.Add(new User
            {
                Nome = "Administrador",
                Usuario = "admin",
                Senha = HashSenha("admin123")
            });
            context.SaveChanges();
        }
    }

    private static string HashSenha(string senha)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(senha));
        return Convert.ToHexString(bytes).ToLower();
    }
}
