namespace Demo.Domain.Common;

public class TriParameters
{
    public string? TriPar { get; set; }
    public bool TriDesc { get; set; }

    public string? Nom { get; set; }
    public decimal? PrixMin { get; set; }
    public decimal? PrixMax { get; set; }

    public string? UserName { get; set; }
    public string? Role { get; set; }

    public int Page { get; set; } = 1;
    public int TaillePage { get; set; } = 10;

    public int Skip => (Page - 1) * TaillePage;
    public int Take => Math.Min(TaillePage, 100);


}