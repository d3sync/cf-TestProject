using CloudFin_TestProject.Models;

namespace CloudFin_TestProject.Loaders;

// Common shape every loader maps to. Keep it boring.
public interface IVendorLoader
{
    Task<IReadOnlyList<Vendor>> GetAll(CancellationToken ct);
    Task<Vendor> Get(string id, CancellationToken ct);
    Task Create(Vendor vendor, CancellationToken ct);
    Task Update(Vendor vendor, CancellationToken ct);
    Task Delete(string id, CancellationToken ct);
}
