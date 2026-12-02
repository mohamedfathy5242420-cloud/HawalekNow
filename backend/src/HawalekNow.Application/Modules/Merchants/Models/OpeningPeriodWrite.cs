namespace HawalekNow.Application.Modules.Merchants.Models;

public sealed record OpeningPeriodWrite(string Opens, string Closes, bool ClosesNextDay = false);
