using AutoMapper;
using MyRecipeBook.Communication.Requests;

namespace MyRecipeBook.Application.Services.Automapper;

public class AutoMapping : Profile

{
    public AutoMapping()
    {
        RequestToDomain();
    }

    private void RequestToDomain()
    {
        CreateMap<RequestRegisterUserJson,Domain.Entities.User>()
            .ForMember(destination => destination.Password, options => options.Ignore());
    }
}
