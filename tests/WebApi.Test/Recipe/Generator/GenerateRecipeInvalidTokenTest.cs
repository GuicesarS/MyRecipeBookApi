using CommonTestUtilities.Requests;
using CommonTestUtilities.Tokens;
using FluentAssertions;

namespace WebApi.Test.Recipe.Generator;

public class GenerateRecipeInvalidTokenTest : MyRecipeBookClassFixture
{
    private const string METHOD = "recipe/generate";
    public GenerateRecipeInvalidTokenTest(CustomWebApplicationFactory factory) : base(factory)
    {
    }

    [Fact]
    public async Task Error_Token_Invalid()
    {
        var request = RequestGenerateRecipeJsonBuilder.Build();

        var response = await DoPost(method: METHOD, request: request, token: "invalidToken");

        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Unauthorized);
    }


    [Fact]
    public async Task Error_Token_Empty()
    {
        var request = RequestGenerateRecipeJsonBuilder.Build();

        var response = await DoPost(method: METHOD, request: request, token: string.Empty);

        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Unauthorized);
    }


    [Fact]
    public async Task Error_Token_With_User_NotFound()
    {
        var token = JwtTokenGeneratorBuilder.Build().Generate(Guid.NewGuid());

        var request = RequestGenerateRecipeJsonBuilder.Build();

        var response = await DoPost(method: METHOD, request: request, token: token);

        response.StatusCode.Should().Be(System.Net.HttpStatusCode.Unauthorized);
    }
}
