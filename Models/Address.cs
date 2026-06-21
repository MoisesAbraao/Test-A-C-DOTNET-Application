using System.ComponentModel.DataAnnotations;

namespace AddressManager.Models;

public class Address
{
    public int Id { get; set; }

    [Required]
    [MaxLength(9)]
    public string Cep { get; set; } = string.Empty;

    [Required]
    [MaxLength(200)]
    public string Logradouro { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Complemento { get; set; }

    [Required]
    [MaxLength(100)]
    public string Bairro { get; set; } = string.Empty;

    [Required]
    [MaxLength(100)]
    public string Cidade { get; set; } = string.Empty;

    [Required]
    [MaxLength(2)]
    public string Uf { get; set; } = string.Empty;

    [Required]
    [MaxLength(20)]
    public string Numero { get; set; } = string.Empty;

    public int UserId { get; set; }
    public User User { get; set; } = null!;
}
