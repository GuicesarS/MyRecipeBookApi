using MyRecipeBook.Domain.Entities;
using MyRecipeBook.Domain.Services.Storage;

namespace MyRecipeBook.Infrastructure.Services.Storage;

public class LocalStorageService : IBlobStorageService
{
    public Task<string> Upload(string fileName, Stream file)
    {
        return Task.FromResult($"local://{fileName}");
    }

    public Task Delete(string fileUrl)
    {
        return Task.CompletedTask;
    }

    public Task Upload(User user, Stream file, string fileName)
    {
        throw new NotImplementedException();
    }

    public Task<string> GetFileUrl(User user, string fileName)
    {
        throw new NotImplementedException();
    }

    public Task Delete(User user, string fileName)
    {
        throw new NotImplementedException();
    }

    public Task DeleteContainer(Guid userIdentifier)
    {
        throw new NotImplementedException();
    }
}
