using Demo.Domain.Interface;

using MediatR;

namespace Demo.Application.Features.Recette.Queries.GetAll;

public class GetAllRecetteQueryHandler(
    IRecetteRepository repository) : IRequestHandler<GetAllRecetteQuery, IReadOnlyList<RecetteResponse>>
{
    public async Task<IReadOnlyList<RecetteResponse>> Handle(GetAllRecetteQuery request, CancellationToken ct)
    {
        var recettes = await repository.GetAllAsync(ct);
        return recettes.Select(RecetteResponse.From).ToList();
    }
}