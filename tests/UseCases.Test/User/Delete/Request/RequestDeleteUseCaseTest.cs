using CommonTestUtilities.Entities;
using CommonTestUtilities.LoggedUser;
using CommonTestUtilities.Repositories;
using CommonTestUtilities.ServiceBus;
using FluentAssertions;
using MyRecipeBook.Application.UseCases.User.Delete.Request;

namespace UseCases.Test.User.Delete.Request;

public class RequestDeleteUseCaseTest
{
    [Fact]
    public async Task Success()
    {
        (var user, _) = UserBuilder.Build();

        var useCase = CreateUseCase(user);

        var act = async () => await useCase.Execute();

        await act.Should().NotThrowAsync();
        user.Active.Should().BeFalse();

    }

    private static RequestDeleteUseCase CreateUseCase (MyRecipeBook.Domain.Entities.User user)
    {
        var queue = DeleteQueueBuilder.Build();
        var repository = new UserUpdateOnlyRepositoryBuilder().GetById(user).Build();
        var loggedUser = LoggedUserBuilder.Build(user);
        var unitOfWork = UnitOfWorkBuilder.Build();

        return new RequestDeleteUseCase(queue, repository, loggedUser, unitOfWork);
    }
}
