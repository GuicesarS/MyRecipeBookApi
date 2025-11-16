using CommonTestUtilities.Tokens;
using FluentAssertions;

namespace WebApi.Test.Dashboard;

public class DashboardInvalidTokenTest : MyRecipeBookClassFixture
{
    private const string METHOD = "dashboard";
    public DashboardInvalidTokenTest(CustomWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task Error_Invalid_Token()
    {
        var response = await DoGet(METHOD, token: "invalidToken");

        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Error_Without_Token()
    {

        var response = await DoGet(METHOD, token: string.Empty);

        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Unauthorized);
    }

        [Fact]
        public async Task Error_Token_With_User_NotFound()
        {
            var token = JwtTokenGeneratorBuilder.Build().Generate(Guid.NewGuid());

            var response = await DoGet(METHOD, token: token);

            response.StatusCode.Should().Be(System.Net.HttpStatusCode.Unauthorized);
        }

    }
