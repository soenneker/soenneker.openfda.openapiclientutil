using Soenneker.OpenFda.OpenApiClientUtil.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.OpenFda.OpenApiClientUtil.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public sealed class OpenFdaOpenApiClientUtilTests : HostedUnitTest
{
    private readonly IOpenFdaOpenApiClientUtil _openapiclientutil;

    public OpenFdaOpenApiClientUtilTests(Host host) : base(host)
    {
        _openapiclientutil = Resolve<IOpenFdaOpenApiClientUtil>(true);
    }

    [Test]
    public async System.Threading.Tasks.Task ReusesClient()
    {
        var first = await _openapiclientutil.Get();
        await Assert.That(ReferenceEquals(first, await _openapiclientutil.Get())).IsTrue();
    }
}
