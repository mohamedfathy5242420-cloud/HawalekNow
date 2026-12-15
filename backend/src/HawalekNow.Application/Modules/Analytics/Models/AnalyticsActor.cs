namespace HawalekNow.Application.Modules.Analytics.Models;

// Constructed by the trusted HTTP adapter from the session or protected visitor cookie.
public readonly record struct AnalyticsActor(Guid Id, bool Anonymous);
