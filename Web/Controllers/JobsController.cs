using Microsoft.AspNetCore.Mvc;
using Web.Models;

namespace Web.Controllers;

public class JobsController : Controller
{
    private readonly IHttpClientFactory _httpClientFactory;

    public JobsController(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    public async Task<IActionResult> Index()
    {
        var client = _httpClientFactory.CreateClient();

        var jobs = await client.GetFromJsonAsync<List<JobDto>>("http://localhost:5088/api/jobs");

        return View(jobs);
    }

    public async Task<IActionResult> Detail(int id)
    {
        var client = _httpClientFactory.CreateClient();

        var job = await client.GetFromJsonAsync<JobDto>(
            $"http://localhost:5088/api/jobs/{id}"
        );

        if (job == null)
            return NotFound();

        return View(job);
    }

    [HttpGet]
    public IActionResult Create()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateJobDto model)
    {
        var client = _httpClientFactory.CreateClient();

        var response = await client.PostAsJsonAsync(
            "http://localhost:5088/api/jobs",
            model
        );
        
        if (response.IsSuccessStatusCode)
        {
            return RedirectToAction(nameof(Index));
        }

        return View(model);
    }
}