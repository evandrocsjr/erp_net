using erp_net.Domain.Client;
using FluentAssertions;

namespace erp_net_test.Domain.Client;

public class ClientTest
{
    [Fact]
    public void Should_Create_a_valid_client()
    {
        var dateTimeNow = DateTimeOffset.UtcNow;

        var client = new ClientEntity(
            "Name test",
            "email@email.com"
        );
        
        client.Name.Should().Be("Name test");
        client.Email.Should().Be("email@email.com");
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData(" ")]
    public void Should_not_create_client_with_invalid_name(string invalidName)
    {
        Action act = () => new ClientEntity(
                invalidName,
                "email@email.com"
            );
        
        act.Should().Throw<ArgumentException>()
            .WithMessage("*Name*");
    }
}