using MyRecipeBook.Domain.Entities;

namespace MyRecipeBook.Domain.Services.Storage;

public interface IBlobStorageService
{
    Task Upload(User user, string fileName);
}
