using CommonTestUtilities.Entities;
using CommonTestUtilities.Repositories;
using CommonTestUtilities.Tokens;
using FluentAssertions;
using MyRecipeBook.Application.UseCases.Login.ExternalLogin;

namespace UseCases.Test.Login.ExternalLogin;

public class ExternalLoginUseCaseTest
{
    [Fact]
    public async Task Success_User_Exist()
    {
        (var user, var _) = UserBuilder.Build();

        var useCase = CreateUseCase(user);

        var result = await useCase.Execute(user.Name, user.Email);

        result.Should().NotBeNullOrWhiteSpace();

    }

    [Fact]
    public async Task Success_NewUser()
    {
        (var user, _) = UserBuilder.Build();

        var useCase = CreateUseCase();

        var result = await useCase.Execute(user.Name, user.Email);

        result.Should().NotBeNullOrWhiteSpace();

    }

    private static ExternalLoginUseCase CreateUseCase(MyRecipeBook.Domain.Entities.User? user = null)
    {
        var writeRepository = UserWriteOnlyRepositoryBuilder.Build();
        var userRepository = new UserReadOnlyRepositoryBuilder();
        var generateToken = JwtTokenGeneratorBuilder.Build();
        var unitOfWork = UnitOfWorkBuilder.Build();

        if(user is not null)
        {
            userRepository.GetByEmailReturn(user);
        }

        return new ExternalLoginUseCase(userRepository.Build(), writeRepository, unitOfWork, generateToken);
    }
}
