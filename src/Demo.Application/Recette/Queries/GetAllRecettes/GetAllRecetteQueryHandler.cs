using Demo.Domain.Interface;

using MediatR;

namespace Demo.Application.Recette.Queries.GetAllRecettes;

public class GetAllRecetteQueryHandler : IRequestHandler<GetAllRecetteQuery , IReadOnlyList<RecetteDto>>
{
    private readonly IRecetteRepository _repository ; 

    public GetAllRecetteQueryHandler(IRecetteRepository repo)
    {
        _repository = repo ;
    }

    public async Task<IReadOnlyList<RecetteDto>> Handle(GetAllRecetteQuery request , CancellationToken ct)
    {
        var recettes = await _repository.GetAllAsync(ct);
        return recettes.Select(RecetteDto.From).ToList();

    }
}