using Xunit;

namespace VMS.IntegrationTests.Fixtures;

[CollectionDefinition(nameof(IntegrationCollection))]
public class IntegrationCollection : ICollectionFixture<IntegrationTestFixture>
{
}
