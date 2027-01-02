using Microsoft.AspNetCore.Mvc;
using TerraQuest.Data;
using TerraQuest.Models;
using TerraQuest.Services;

namespace TerraQuest.Controllers;

[ApiController]
[Route("api/[controller]")]
public class QuizzesController(QuizService service): ControllerBase
{
    [HttpPost]
    public IActionResult StartQuiz(QuizSettings settings)
    {
        return Ok(settings);
    }
}