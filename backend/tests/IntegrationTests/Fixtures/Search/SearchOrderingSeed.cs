namespace HawalekNow.IntegrationTests;

public sealed record SearchOrderingSeed(ProductPublicationSetup Source, IReadOnlyDictionary<string, Guid> ProductIds);
