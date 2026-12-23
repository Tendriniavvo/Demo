using Demo.Domain.Interface;

using MediatR;

namespace Demo.Application.Features.Recette.Queries.GetById;

public class GetRecetteByIdQueryHandler(IRecetteRepository repository) : IRequestHandler<GetRecetteByIdQuery, RecetteResponse?>
{
    public async Task<RecetteResponse?> Handle(GetRecetteByIdQuery request, CancellationToken ct)
    {
        var recette = await repository.GetByIdAsync(request.Id, ct);

        if (recette is null)
        {
            return null;
        }

        return new RecetteResponse(recette.Id, recette.PlatId, recette.IngredientId, recette.Instruction);
    }
}