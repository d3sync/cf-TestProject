using CloudFin_TestProject.Loaders.File;
using CloudFin_TestProject.Loaders.SqlServer;

namespace CloudFin_TestProject.Loaders;

public static class VendorLoaderRegistration
{
    public static IServiceCollection AddVendorLoader(this IServiceCollection services, IConfiguration config)
    {
        var section = config.GetSection("VendorLoaders");
        var active = section["Active"];

        switch (active?.ToLowerInvariant())
        {
            case "file":
                services.Configure<FileLoaderOptions>(section.GetSection("File"));
                services.AddSingleton<IVendorLoader, FileVendorLoader>();
                break;

            case "sqlserver":
                services.Configure<SqlServerLoaderOptions>(section.GetSection("SqlServer"));
                services.AddSingleton<IVendorLoader, SqlVendorLoader>();
                break;

            default:
                throw new InvalidOperationException(
                    $"VendorLoaders:Active is '{active}'. Expected one of: File, SqlServer.");
        }

        return services;
    }
}
