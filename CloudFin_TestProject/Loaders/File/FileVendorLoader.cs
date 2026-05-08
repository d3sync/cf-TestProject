using CloudFin_TestProject.Models;
using FileLoader;
using Microsoft.Extensions.Options;

namespace CloudFin_TestProject.Loaders.File;

public class FileLoaderOptions
{
    public string FilePath { get; set; } = "";
}

internal sealed class FileVendorLoader : IVendorLoader
{
    private readonly Loader _loader;

    public FileVendorLoader(IOptions<FileLoaderOptions> options)
    {
        _loader = new Loader(options.Value.FilePath);
    }

    public Task<IReadOnlyList<Vendor>> GetAll(CancellationToken ct)
        => Task.FromResult<IReadOnlyList<Vendor>>(_loader.LoadSuppliers().Select(ToVendor).ToList());

    public Task<Vendor> Get(string id, CancellationToken ct)
        => Task.FromResult(ToVendor(_loader.LoadSupplier(id)));

    public Task Create(Vendor v, CancellationToken ct)
    {
        _loader.InsertSupplier(ToSupplier(v));
        return Task.CompletedTask;
    }

    public Task Update(Vendor v, CancellationToken ct)
    {
        _loader.UpdateSupplier(ToSupplier(v));
        return Task.CompletedTask;
    }

    public Task Delete(string id, CancellationToken ct)
    {
        _loader.DeleteSupplier(id);
        return Task.CompletedTask;
    }

    private static Vendor ToVendor(Supplier s) => new() { Id = s.Id, Name = s.Name, Address = s.Address };
    private static Supplier ToSupplier(Vendor v) => new() { Id = v.Id, Name = v.Name, Address = v.Address };
}
