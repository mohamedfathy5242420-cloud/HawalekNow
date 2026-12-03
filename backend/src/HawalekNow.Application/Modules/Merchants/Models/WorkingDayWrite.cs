namespace HawalekNow.Application.Modules.Merchants.Models;

public sealed record WorkingDayWrite(int Day, bool Closed, IReadOnlyList<OpeningPeriodWrite> Periods);
