using CloudFin_TestProject.Models;
using Microsoft.Extensions.Options;
using SqlServerLoader;

namespace CloudFin_TestProject.Loaders.SqlServer;

public class SqlServerLoaderOptions
{
    public string Server { get; set; } = "";
    public string UserId { get; set; } = "";
    public string Password { get; set; } = "";
}

internal sealed class SqlVendorLoader : IVendorLoader
{
    private readonly DataLoader _loader;

    public SqlVendorLoader(IOptions<SqlServerLoaderOptions> options)
    {
        var o = options.Value;
        _loader = new DataLoader(o.Server, o.UserId, o.Password);
    }

    public async Task<IReadOnlyList<Vendor>> GetAll(CancellationToken ct)
        => (await _loader.LoadTraders()).Select(ToVendor).ToList();

    public async Task<Vendor> Get(string id, CancellationToken ct)
        => ToVendor(await _loader.LoadTrader(id));

    public Task Create(Vendor v, CancellationToken ct) => _loader.InsertTrader(ToTrader(v));
    public Task Update(Vendor v, CancellationToken ct) => _loader.UpdateTrader(ToTrader(v));
    public Task Delete(string id, CancellationToken ct) => _loader.DeleteTrader(id);

    private static Vendor ToVendor(Trader t) => new() { Id = t.Code, Name = t.Description, Address = t.Street };
    private static Trader ToTrader(Vendor v) => new() { Code = v.Id, Description = v.Name, Street = v.Address };
}
