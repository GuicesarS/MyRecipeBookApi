using MyRecipeBook.Domain.Extensions;
using MyRecipeBook.Domain.Repositories;
using MyRecipeBook.Domain.Repositories.Recipe;
using MyRecipeBook.Domain.Services.LoggedUser;
using MyRecipeBook.Domain.Services.Storage;
using MyRecipeBook.Exceptions;
using MyRecipeBook.Exceptions.ExceptionsBase;

namespace MyRecipeBook.Application.UseCases.Recipe.Delete;

public class DeleteRecipeUseCase : IDeleteRecipeUseCase
{
    private readonly ILoggedUser _loggerUser;
    private readonly IRecipeReadOnlyRepository _repositoryRead;
    private readonly IRecipeWriteOnlyRepository _repositoryWrite;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IBlobStorageService _blobStorageService;

    public DeleteRecipeUseCase(
       ILoggedUser loggerUser,
       IRecipeReadOnlyRepository repositoryRead,
       IRecipeWriteOnlyRepository repositoryWrite,
       IUnitOfWork unitOfWork,
       IBlobStorageService blobStorageService)
    {
        _loggerUser = loggerUser;
        _repositoryRead = repositoryRead;
        _repositoryWrite = repositoryWrite;
        _unitOfWork = unitOfWork;
        _blobStorageService = blobStorageService;
    }
    public async Task Execute(long recipeId)
    {
        var loggedUser = await _loggerUser.User();

        var recipe = await _repositoryRead.GetRecipeById(loggedUser, recipeId);

        if (recipe is null)
            throw new NotFoundException(ResourceMessageException.RECIPE_NOT_FOUND);

        if (recipe.ImageIdentifier.NotEmpty())
            await _blobStorageService.Delete(loggedUser, recipe.ImageIdentifier);

        await _repositoryWrite.Delete(recipeId);

        await _unitOfWork.Commit();
    }

}
