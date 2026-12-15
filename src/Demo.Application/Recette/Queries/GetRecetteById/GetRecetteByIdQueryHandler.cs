using Demo.Domain.Interface;

using MediatR;

namespace Demo.Application.Recette.Queries.GetRecetteById;

public class GetRecetteByIdQueryHandler : IRequestHandler<GetRecetteByIdQuery , RecetteDto?>
{
    private readonly IRecetteRepository _repository;

    public GetRecetteByIdQueryHandler(IRecetteRepository repo)
    {
        _repository = repo;
    }

    public async Task<RecetteDto?> Handle(GetRecetteByIdQuery request , CancellationToken ct)
    {
        var recette = await _repository.GetByIdAsync(request.Id , ct);

        if(recette is null)
        {
            return null;
        }

        return new RecetteDto(recette.Id , recette.PlatId , recette.IngredientId , recette.Instruction);
    }
}