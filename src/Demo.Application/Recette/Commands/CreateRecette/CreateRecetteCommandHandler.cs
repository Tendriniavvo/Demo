using Demo.Domain.Interface;
using MediatR;
using Demo.Domain.Entity

namespace Demo.Application.Recette.Commands.CreateRecette;

public class CreateRecetteCommandHandler : IRequestHandler<CreateRecetteCommand , RecetteDto>
{
    private readonly IRecetteRepository recetteRepo;
    private readonly 

    public CreateRecetteCommandHandler (IRecetteRepository repo)
    {
        _repository = repo;
    }

    public async Task<RecetteDto> Handle(CreateRecetteCommand request , CancellationToken ct)
    {
        var recette = new Recette(request.Plat.Id, request.Plat , request.Ingredient.Id , request.Ingredient ,request.Instruction)
    }
}