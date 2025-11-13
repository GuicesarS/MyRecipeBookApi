namespace MyRecipeBook.Application.UseCases.User.Delete.Delete;

public interface IDeleteUserAccountIseCase
{
    Task Execute(Guid userIdentifier);
}
