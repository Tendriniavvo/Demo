using Demo.Domain.Interface;

using MediatR;

namespace Demo.Application.Features.Recette.Queries.GetAllRecettes;

public class GetAllRecetteQueryHandler(
    IRecetteRepository repository) : IRequestHandler<GetAllRecetteQuery, IReadOnlyList<RecetteDto>>
{
    public async Task<IReadOnlyList<RecetteDto>> Handle(GetAllRecetteQuery request, CancellationToken ct)
    {
        var recettes = await repository.GetAllAsync(ct);
        return recettes.Select(RecetteDto.From).ToList();
    }
}