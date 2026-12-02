using System.ComponentModel.DataAnnotations;

namespace HawalekNow.IntegrationTests.Fixtures.ApiErrors;

public sealed class BindingInput
{
    public int Number { get; set; }

    [Required(ErrorMessage = "validation-secret")]
    public string? Password { get; set; }
}
