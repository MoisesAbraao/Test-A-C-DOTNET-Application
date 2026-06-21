using System.ComponentModel.DataAnnotations;

namespace AddressManager.Models.ViewModels;

public class LoginViewModel
{
    [Required(ErrorMessage = "Usuário é obrigatório")]
    [Display(Name = "Usuário")]
    public string Usuario { get; set; } = string.Empty;

    [Required(ErrorMessage = "Senha é obrigatória")]
    [DataType(DataType.Password)]
    public string Senha { get; set; } = string.Empty;
}
