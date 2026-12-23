using Microsoft.AspNetCore.Mvc;
using PatoRestuarant.Models;
using PatoRestuarant.Services.AdminTableServices;

[Route("admin/tables")]
public class AdminTableController : Controller
{
    private readonly ITableService _tableService;

    public AdminTableController(ITableService tableService)
    {
        _tableService = tableService;
    }

    [HttpGet("")]
    public IActionResult Index()
    {
        var model = _tableService.GetDashboard();
        return View(model);
    }

    [HttpGet("create")]
    public IActionResult Create()
    {
        return View(new Table());
    }

    [HttpPost("create")]
    public IActionResult Create(Table table)
    {
        if (!ModelState.IsValid) return View(table);

        _tableService.CreateTable(table);
        return RedirectToAction("Index");
    }

    [HttpGet("detials/{id}")]
    public IActionResult Detials(int id)
    {
        var table = _tableService.GetTable(id);
        if (table == null) return RedirectToAction("Index");
        return View(table);

    }

    [HttpGet("edit/{id}")]
    public IActionResult Edit(int id)
    {
        var table = _tableService.GetTable(id);
        if (table == null) return RedirectToAction("Index");
        return View(table);
    }

    [HttpPost("edit/{id}")]
    public IActionResult Edit(Table table)
    {
        if (!ModelState.IsValid) return View(table);

        _tableService.EditTable(table);
        return RedirectToAction("Index");
    }

    [HttpGet("delete/{id}")]
    public IActionResult Delete(int id)
    {
        var table = _tableService.GetTable(id);
        if (table == null) return RedirectToAction("Index");
        return View(table);
    }

    [HttpPost("delete/{id}")]
    public IActionResult ConfirmDelete(int id)
    {
        _tableService.RemoveTable(id);
        return RedirectToAction("Index");
    }

    [HttpPost("toggle-status/{id}")]
    public IActionResult ToggleStatus(int id)
    {
        _tableService.ToggleStatus(id);
        return RedirectToAction("Index");
    }
}
