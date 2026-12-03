using BibliotecMVC.Data;
using BibliotecMVC.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace BibliotecMVC.Controllers;

//Permite o acesso apenas aos usuários autenticados (adm e aluno)
[Authorize(Roles = "Administrador, Aluno")]
public class LivroController : Controller
{
    private readonly AppDbContext _context;

    public LivroController(AppDbContext context)
    {
        _context = context;
    }

    //Lista os livros cadastrados no banco de dados.
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        List<Livro> livros = await _context.Livro
            .Include(I => I.IdAutorNavigation)
            .Include(I => I.IdStatusNavigation)
            .Include(I => I.IdCategoria)
            .ToListAsync();

            if (User.IsInRole("Administrador"))
            {
                //retorna a view de listagem de adm enviando a lista de livros
                return View("ListagemAdministrador", livros);
            }

            //retorna a view de listagem de aluno enviando a listagem de livros
            return View("ListagemAluno", livros);
    }
}