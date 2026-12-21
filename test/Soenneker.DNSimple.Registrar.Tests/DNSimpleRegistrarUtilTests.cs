using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Soenneker.DNSimple.Registrar.Abstract;
using Soenneker.Tests.HostedUnit;

namespace Soenneker.DNSimple.Registrar.Tests;

[ClassDataSource<Host>(Shared = SharedType.PerTestSession)]
public class DNSimpleRegistrarUtilTests : HostedUnitTest
{
    private readonly IDNSimpleRegistrarUtil _util;

    public DNSimpleRegistrarUtilTests(Host host) : base(host)
    {
        _util = Resolve<IDNSimpleRegistrarUtil>(true);
    }

    [Test]
    public void Default()
    {

    }

    [Test]
    public async Task Requests_follow_the_current_client_and_account(CancellationToken cancellationToken)
    {
        using var provider = new RecordingClientProvider();
        using var config = new ConfigurationManager();
        config["DNSimple:AccountId"] = "456";
        var util = new DNSimpleRegistrarUtil(provider, config);

        await util.CheckDomainAvailability("example.com", cancellationToken);
        Uri first = provider.LastRequest!;
        await util.CheckDomainAvailability("example.com", cancellationToken);
        if (provider.LastRequest != first || first.Host != "first.invalid" || !first.AbsolutePath.StartsWith("/v2/456/", StringComparison.Ordinal))
            throw new InvalidOperationException("Unexpected configured account route.");

        provider.ReplaceClient();
        await util.CheckDomainAvailability("example.com", cancellationToken);
        if (provider.LastRequest?.Host != "second.invalid" || provider.LastRequest.AbsolutePath != first.AbsolutePath)
            throw new InvalidOperationException("A previous client was reused.");
    }
}
