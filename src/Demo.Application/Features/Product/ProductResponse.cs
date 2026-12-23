namespace Demo.Application.Features.Product;

using Demo.Domain.Entity;

public record ProductResponse(Guid Id, string Nom, string Description, decimal Prix);