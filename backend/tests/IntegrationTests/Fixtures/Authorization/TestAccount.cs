using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Json;
using HawalekNow.Api.Modules.Identity;
using HawalekNow.Application.Modules.Identity.Models;
using HawalekNow.Application.Modules.Merchants.Contracts;
using HawalekNow.Domain.Modules.Identity;
using HawalekNow.Domain.Modules.Merchants;
using HawalekNow.Infrastructure.Modules.Identity;
using HawalekNow.Infrastructure.Shared.Messaging;
using HawalekNow.Infrastructure.Shared.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;

namespace HawalekNow.IntegrationTests.Fixtures.Authorization;

internal sealed record TestAccount(Guid Id, string Name, string Email, string Password, AccountType Type);
