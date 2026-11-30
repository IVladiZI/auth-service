using AuthService.Api.Attributes;
using AuthService.Application.Common.Mediator;
using AuthService.Application.Credentials.Commands.RegisterCredential;
using AuthService.Contracts.Credentials;
using Microsoft.AspNetCore.Mvc;

namespace AuthService.Api.Controllers;

[ApiController]
[Route("api/auth/credentials")]
public class CredentialsController(ISender sender) : ControllerBase
{
    /// <summary>Registra la contraseña de un usuario existente en UserManagement.</summary>
    [HttpPost(Name = "RegisterCredential")]
    [CreatedOnSuccess]
    [ProducesResponseType(StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status409Conflict)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status422UnprocessableEntity)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> RegisterCredential(
        [FromBody] RegisterCredentialRequest request,
        CancellationToken cancellationToken)
    {
        var result = await sender.Send(
            new RegisterCredentialCommand(request.UserId, request.Password),
            cancellationToken);

        // ResultToActionResultFilter convierte este Result en el HTTP que corresponda.
        return new ObjectResult(result);
    }
}