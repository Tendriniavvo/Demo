using Demo.Domain.Common;
using Demo.Domain.Entity;
using MediatR;

namespace Demo.Application.Features.Plat.Queries.GetPlatTries;

public class GetPlatTriesQuery : IRequest<List<PlatDto>>
{
    public TriParameters triParameters { get; set; } = new();
}