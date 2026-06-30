using Microsoft.AspNetCore.Mvc;
using TrainingDirectory.api.Services;

namespace TrainingDirectory.api.Controllers;

[ApiController]
[Route("/api/trainees")]
public class TraineeController : ControllerBase
{
    private readonly TraineeService _service;

    public TraineeController(TraineeService service)
    {
        _service = service;
    }

    [HttpGet("{Id:int}")]
    public async Task<IResult> GetByIdAsync(int Id)
    {
        HttpResponseMessage httpResponse = await _service.GetByIdAsync(Id);
        string content = await httpResponse.Content.ReadAsStringAsync();
        string contentType = httpResponse.Content.Headers.ContentType?.MediaType??"application/json";
        return Results.Content(content, contentType, statusCode: (int)httpResponse.StatusCode);
    }
}
