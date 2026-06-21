using AddressManager.Data;
using AddressManager.Models;
using AddressManager.Models.ViewModels;
using AddressManager.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using System.Text;

namespace AddressManager.Controllers;

[Authorize]
public class AddressesController : Controller
{
    private readonly ApplicationDbContext _context;
    private readonly IViaCepService _viaCepService;

    public AddressesController(ApplicationDbContext context, IViaCepService viaCepService)
    {
        _context = context;
        _viaCepService = viaCepService;
    }

    private int GetUserId() =>
        int.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);

    public async Task<IActionResult> Index()
    {
        var addresses = await _context.Addresses
            .Where(a => a.UserId == GetUserId())
            .OrderBy(a => a.Cidade).ThenBy(a => a.Logradouro)
            .ToListAsync();
        return View(addresses);
    }

    [HttpGet]
    public IActionResult Create() => View(new AddressFormViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(AddressFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var address = new Address
        {
            Cep = model.Cep,
            Logradouro = model.Logradouro,
            Complemento = model.Complemento,
            Bairro = model.Bairro,
            Cidade = model.Cidade,
            Uf = model.Uf.ToUpper(),
            Numero = model.Numero,
            UserId = GetUserId()
        };

        _context.Addresses.Add(address);
        await _context.SaveChangesAsync();
        TempData["Sucesso"] = "Endereço cadastrado com sucesso!";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var address = await _context.Addresses
            .FirstOrDefaultAsync(a => a.Id == id && a.UserId == GetUserId());

        if (address == null) return NotFound();

        var model = new AddressFormViewModel
        {
            Id = address.Id,
            Cep = address.Cep,
            Logradouro = address.Logradouro,
            Complemento = address.Complemento,
            Bairro = address.Bairro,
            Cidade = address.Cidade,
            Uf = address.Uf,
            Numero = address.Numero
        };

        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, AddressFormViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var address = await _context.Addresses
            .FirstOrDefaultAsync(a => a.Id == id && a.UserId == GetUserId());

        if (address == null) return NotFound();

        address.Cep = model.Cep;
        address.Logradouro = model.Logradouro;
        address.Complemento = model.Complemento;
        address.Bairro = model.Bairro;
        address.Cidade = model.Cidade;
        address.Uf = model.Uf.ToUpper();
        address.Numero = model.Numero;

        await _context.SaveChangesAsync();
        TempData["Sucesso"] = "Endereço atualizado com sucesso!";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        var address = await _context.Addresses
            .FirstOrDefaultAsync(a => a.Id == id && a.UserId == GetUserId());

        if (address == null) return NotFound();

        _context.Addresses.Remove(address);
        await _context.SaveChangesAsync();
        TempData["Sucesso"] = "Endereço excluído com sucesso!";
        return RedirectToAction(nameof(Index));
    }

    [HttpGet]
    public async Task<IActionResult> BuscarCep(string cep)
    {
        var resultado = await _viaCepService.BuscarEnderecoPorCepAsync(cep);
        if (resultado == null)
            return Json(new { sucesso = false, mensagem = "CEP não encontrado." });

        return Json(new
        {
            sucesso = true,
            cep = resultado.Cep,
            logradouro = resultado.Logradouro,
            complemento = resultado.Complemento,
            bairro = resultado.Bairro,
            cidade = resultado.Localidade,
            uf = resultado.Uf
        });
    }

    public async Task<IActionResult> ExportarCsv()
    {
        var addresses = await _context.Addresses
            .Where(a => a.UserId == GetUserId())
            .OrderBy(a => a.Cidade).ThenBy(a => a.Logradouro)
            .ToListAsync();

        var sb = new StringBuilder();
        sb.AppendLine("CEP,Logradouro,Numero,Complemento,Bairro,Cidade,UF");

        foreach (var addr in addresses)
        {
            sb.AppendLine(
                $"\"{addr.Cep}\"," +
                $"\"{addr.Logradouro}\"," +
                $"\"{addr.Numero}\"," +
                $"\"{addr.Complemento ?? ""}\"," +
                $"\"{addr.Bairro}\"," +
                $"\"{addr.Cidade}\"," +
                $"\"{addr.Uf}\"");
        }

        var bytes = Encoding.UTF8.GetPreamble()
            .Concat(Encoding.UTF8.GetBytes(sb.ToString()))
            .ToArray();

        return File(bytes, "text/csv", "enderecos.csv");
    }
}
