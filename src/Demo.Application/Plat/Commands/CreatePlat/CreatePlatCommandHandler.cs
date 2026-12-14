using Demo.Domain.Interface;
using MediatR;
using PlatEntity = Demo.Domain.Entity.Plat;

namespace Demo.Application.Plat.Commands.CreatePlat;


public class CreatePlatCommandHandler : IRequestHandler<CreatePlatCommand , PlatDto>
{
    private readonly IPlatRepository _repository;

    public CreatePlatCommandHandler(IPlatRepository repo)
    {
        _repository = repo;
    }

    public async Task<PlatDto> Handle(CreatePlatCommand request , CancellationToken ct )
    {
        var plat = new PlatEntity(request.nom , request.prix , request.info);
        await _repository.AddAsync(plat , ct);

        return new PlatDto(plat.Id , plat.Nom , plat.Prix , plat.Info);
    }
}