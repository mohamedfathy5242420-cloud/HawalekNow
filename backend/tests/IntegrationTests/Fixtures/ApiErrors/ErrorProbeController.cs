using HawalekNow.Api.Shared.Errors;
using HawalekNow.Application.Shared.Results;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace HawalekNow.IntegrationTests.Fixtures.ApiErrors;

[ApiController]
[Route("probe")]
public sealed class ErrorProbeController(ISender sender) : ControllerBase
{
    [HttpGet("result/{kind}")]
    public async Task<IActionResult> Expected(ErrorKind kind) => (await sender.Send(new ExpectedCommand(kind), HttpContext.RequestAborted)).ToActionResult(HttpContext);
    [HttpGet("generic-result/{kind}")]
    public IActionResult GenericExpected(ErrorKind kind) => Result<int>.Failure(new Error(kind)).ToActionResult(HttpContext);
    [HttpGet("success")]
    public IActionResult Success() => Result<int>.Success(42).ToActionResult(HttpContext);
    [HttpGet("null-success")]
    public IActionResult NullSuccess() => Result<string?>.Success(null).ToActionResult(HttpContext);
    [HttpGet("mvc-null")]
    public IActionResult MvcNull() => Ok(null);
    [HttpGet("empty")]
    public IActionResult EmptySuccess() => Result.Success().ToActionResult(HttpContext);
    [HttpGet("mvc-not-found")]
    public IActionResult MvcNotFound() => NotFound();
    [HttpGet("other-client-error")]
    public IActionResult OtherClientError() => StatusCode(418);
    [HttpPost("binding")]
    public IActionResult Binding(BindingInput input) => Ok(input.Number);
    [HttpPost("send/{mode}")]
    public async Task<IActionResult> Send(string mode, SecretInput input) => (await sender.Send(new SecretCommand(mode, input), HttpContext.RequestAborted)).ToActionResult(HttpContext);
}
