using CommonTestUtilities.BlobStrorage;
using CommonTestUtilities.Entities;
using CommonTestUtilities.Repositories;
using FluentAssertions;
using MyRecipeBook.Application.UseCases.User.Delete.Delete;

namespace UseCases.Test.User.Delete.Delete;

public class DeleteUserAccountUseCaseTest
{
    [Fact]
    public async Task Success()
    {
       (var user, _) = UserBuilder.Build();

        var useCase = CreateUseCase();

        var act = async () => await useCase.Execute(user.UserIdentifier);

        await act.Should().NotThrowAsync();
    }

    private static DeleteUserAccountUseCase CreateUseCase()
    {
        var blobStorage = new BlobStorageServiceBuilder().Build();
        var repository = UserDeleteOnlyRepository.Build();
        var unitOfWork = UnitOfWorkBuilder.Build();

        return new DeleteUserAccountUseCase(repository,unitOfWork,blobStorage);
    }
}
