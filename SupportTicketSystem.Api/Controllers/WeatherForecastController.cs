using Microsoft.AspNetCore.Mvc;

namespace SupportTicketSystem.API.Controllers;

[ApiController]
[Route("[controller]")]
public class UserController : ControllerBase {
	private static readonly string[] Summaries =
	    ["John", "Doe", "Tom", "Fulan"];

	[HttpGet]
	public IEnumerable<string> Get() => Summaries;
}
