using Moq;
using MyRecipeBook.Domain.Entities;
using MyRecipeBook.Domain.Repositories.User;

namespace CommonTestUtilities.Repositories;

public class UserReadOnlyRepositoryBuilder
{
    private readonly Mock<IUserReadOnlyRepository> _repository;
    public UserReadOnlyRepositoryBuilder() => _repository = new Mock<IUserReadOnlyRepository>();

    public void ExistUserWithEmail(string email)
    {
        _repository.Setup(repository => repository.ExistUserWithEmail(email)).ReturnsAsync(true);
    }
    public void GetByEmailAndPassword(User user)
    {
        _repository.Setup(repository => repository.GetByEmailAndPassword(user.Email, user.Password)).ReturnsAsync(user);
    }

    public void GetByEmailReturn(User? user)
    {
        _repository.Setup(repository => repository.GetByEmail(It.IsAny<string>()))
            .ReturnsAsync(user);
    }
    public IUserReadOnlyRepository Build() => _repository.Object;
}
