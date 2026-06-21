using System.ComponentModel.DataAnnotations;

namespace AddressManager.Models.ViewModels;

public class AddressFormViewModel
{
    public int Id { get; set; }

    [Required(ErrorMessage = "CEP é obrigatório")]
    [MaxLength(9)]
    [Display(Name = "CEP")]
    public string Cep { get; set; } = string.Empty;

    [Required(ErrorMessage = "Logradouro é obrigatório")]
    [MaxLength(200)]
    public string Logradouro { get; set; } = string.Empty;

    [MaxLength(200)]
    public string? Complemento { get; set; }

    [Required(ErrorMessage = "Bairro é obrigatório")]
    [MaxLength(100)]
    public string Bairro { get; set; } = string.Empty;

    [Required(ErrorMessage = "Cidade é obrigatória")]
    [MaxLength(100)]
    public string Cidade { get; set; } = string.Empty;

    [Required(ErrorMessage = "UF é obrigatória")]
    [MaxLength(2)]
    [Display(Name = "Estado (UF)")]
    public string Uf { get; set; } = string.Empty;

    [Required(ErrorMessage = "Número é obrigatório")]
    [MaxLength(20)]
    [Display(Name = "Número")]
    public string Numero { get; set; } = string.Empty;
}
