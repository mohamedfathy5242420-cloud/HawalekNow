using MediatR;

namespace HawalekNow.IntegrationTests.Fixtures.Pipeline;

public sealed record SampleCommand(
    int Number,
    string Password = "password-secret",
    string OTP = "otp-secret",
    string Tokens = "token-secret",
    string Cookies = "cookie-secret") : IRequest<string>;
