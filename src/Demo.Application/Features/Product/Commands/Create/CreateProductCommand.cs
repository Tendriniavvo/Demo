using MediatR;
using Demo.Domain.Entity;
namespace Demo.Application.Features.Product.Commands.Create;


public record CreateProductCommand(string Nom, string Description, decimal Prix) : IRequest<ProductResponse>;

