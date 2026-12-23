using Demo.Domain.Common;
using Demo.Domain.Entity;
using MediatR;

namespace Demo.Application.Features.Plat.Queries.GetTries;

public class GetPlatTriesQuery : IRequest<List<PlatResponse>>
{
    public TriParameters triParameters { get; set; } = new();
}