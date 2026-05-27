namespace Lab2Prn.Services.Options;

public sealed class JwtOptions
{
    public string Issuer { get; set; } = "Lab2Prn";
    public string Audience { get; set; } = "Lab2Prn.Client";
    public string Secret { get; set; } = string.Empty;
    public int ExpiresInMinutes { get; set; } = 60;
    public int RefreshTokenDays { get; set; } = 7;
}
