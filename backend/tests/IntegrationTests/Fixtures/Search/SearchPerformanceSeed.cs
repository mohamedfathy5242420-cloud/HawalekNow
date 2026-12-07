namespace HawalekNow.IntegrationTests;

public sealed record SearchPerformanceSeed(ProductPublicationSetup Source, int Products, int Listings, int Branches, double ProjectionMilliseconds, double PopulationMilliseconds);
