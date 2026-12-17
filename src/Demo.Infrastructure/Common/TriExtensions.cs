using System.Reflection;
using Demo.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace Demo.Infrastructure.Common;

public static class TriExtensions
{

    public static IQueryable<T> AppliquerQuery<T>(this IQueryable<T> query, TriParameters p, Expression<Func<T, decimal>>? champNumerique = null T : class
    {
        if(!string.IsNullOrWhiteSpace(p.Recherche))
        {
            query = query.
        }
    }



    public static IQueryable<T> AppliquerTri<T>(this IQueryable<T> query, TriParameters parametres) where T : class
    {
        var propertyName = string.IsNullOrWhiteSpace(parametres.TriPar)
            ? "Id"
            : typeof(T).GetProperty(
                  parametres.TriPar.Trim(),
                  BindingFlags.IgnoreCase | BindingFlags.Public | BindingFlags.Instance)?.Name ?? "Id";

        return parametres.TriDesc
            ? query.OrderByDescending(x => EF.Property<object>(x, propertyName))
            : query.OrderBy(x => EF.Property<object>(x, propertyName));
    }

    private static IQueryable<T> Rechercher<T>(this IQueryable<T> query, string terme)
    {

    }


}