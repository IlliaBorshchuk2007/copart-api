using Tests.Common;
using Xunit;

namespace Api.Tests.Integration;

[CollectionDefinition(Name)]
public sealed class CopartCollection : ICollectionFixture<CopartWebApplicationFactory>
{
    public const string Name = "copart-database";
}
