using ServiceSentinel.Core.Checks;
using ServiceSentinel.Core.Services;

namespace ServiceSentinel.Core.Tests;

public class OvhServiceTests
{
    [Fact]
    public void New_service_has_no_state_until_synchronized()
    {
        var service = new OvhService { ServiceName = "vps-1234.vps.ovh.net", Type = OvhServiceType.Vps };

        Assert.Null(service.State);
        Assert.Null(service.LastSynchronizedAt);
    }

    [Fact]
    public void Default_check_status_is_unknown()
    {
        Assert.Equal(CheckStatus.Unknown, default(CheckStatus));
    }
}
