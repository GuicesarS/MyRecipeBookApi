using AutoMapper;
using MyRecipeBook.Communication.Enums;
using MyRecipeBook.Communication.Requests;
using MyRecipeBook.Communication.Responses;
using Sqids;


namespace MyRecipeBook.Application.Services.Automapper;

public class AutoMapping : Profile
{
    private readonly SqidsEncoder<long> _idEncoder;
    public AutoMapping(SqidsEncoder<long> idEncoder)
    {
        _idEncoder = idEncoder;
        RequestToDomain();
        DomainToResponse();
    }

    private void RequestToDomain()
    {
        CreateMap<RequestRegisterUserJson,Domain.Entities.User>()
            .ForMember(destination => destination.Password, options => options.Ignore());

        CreateMap<RequestRecipeJson, Domain.Entities.Recipe>()
             .ForMember(destination => destination.Instructions, options => options.Ignore())
             .ForMember(destination => destination.Ingredients, options => options.MapFrom(source => source.Ingredients.Distinct()))
             .ForMember(destination => destination.DishTypes, options => options.MapFrom(source => source.DishTypes.Distinct()));

        CreateMap<string, Domain.Entities.Ingredient>()
            .ForMember(destination => destination.Item, options => options.MapFrom(source => source));

        CreateMap<DishType, Domain.Entities.DishType>()
            .ForMember(destination => destination.Type, options => options.MapFrom(source => source));

        CreateMap<RequestInstructionJson, Domain.Entities.Instruction>();
    }
    private void DomainToResponse()
    {
        CreateMap<Domain.Entities.User, ResponseUserProfileJson>();

        CreateMap<Domain.Entities.Recipe, ResponseRegiteredRecipeJson>()
           .ForMember(destination => destination.Id, options => options.MapFrom(source => _idEncoder.Encode(source.Id)));

        CreateMap<Domain.Entities.Recipe, ResponseShortRecipeJson>()
           .ForMember(destination => destination.Id, options => options.MapFrom(source => _idEncoder.Encode(source.Id)))
           .ForMember(destination => destination.AmountIngredients, options => options.MapFrom(source => source.Ingredients.Count));

        CreateMap<Domain.Entities.Recipe, ResponseRecipeJson>()
            .ForMember(destination => destination.Id, options => options.MapFrom(source => _idEncoder.Encode(source.Id)))
            .ForMember(destination => destination.DishTypes, options => options.MapFrom(source => source.DishTypes.Select(recipe => recipe.Type)));

        CreateMap<Domain.Entities.Ingredient, ResponseIngredientJson>()
            .ForMember(destination => destination.Id, options => options.MapFrom(source => _idEncoder.Encode(source.Id)));

        CreateMap<Domain.Entities.Instruction, ResponseInstructionJson>()
            .ForMember(destination => destination.Id, options => options.MapFrom(source => _idEncoder.Encode(source.Id)));
           
    }
}
