using Demo.Domain.Interface;

using MediatR;

namespace Demo.Application.Features.Recette.Queries.GetRecetteById;

public class GetRecetteByIdQueryHandler(
    IRecetteRepository repository) : IRequestHandler<GetRecetteByIdQuery, RecetteDto?>
{
    public async Task<RecetteDto?> Handle(GetRecetteByIdQuery request, CancellationToken ct)
    {
        var recette = await repository.GetByIdAsync(request.Id, ct);

        if (recette is null)
        {
            return null;
        }

        return new RecetteDto(recette.Id, recette.PlatId, recette.IngredientId, recette.Instruction);
    }
}