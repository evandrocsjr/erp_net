using erp_net.Domain.ValueObjects;
using FluentAssertions;

namespace erp_net_test.Domain.ValueObjects;

public class EmailTests
{
    [Fact]
    public void Should_create_valid_email()
    {
        var email = new Email("email@email.com");
        
        email.Value.Should().Be("email@email.com");
    }
}