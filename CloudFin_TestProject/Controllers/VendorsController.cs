using CloudFin_TestProject.Loaders;
using CloudFin_TestProject.Models;
using Microsoft.AspNetCore.Mvc;

namespace CloudFin_TestProject.Controllers;

[ApiController]
[Route("api/vendors")]
public class VendorsController : ControllerBase
{
    private readonly IVendorLoader _loader;

    public VendorsController(IVendorLoader loader) => _loader = loader;

    [HttpGet]
    public async Task<IReadOnlyList<Vendor>> GetAll(CancellationToken ct)
        => await _loader.GetAll(ct);

    [HttpGet("{id}")]
    public async Task<Vendor> Get(string id, CancellationToken ct)
        => await _loader.Get(id, ct);

    [HttpPost]
    public async Task<ActionResult<Vendor>> Create([FromBody] Vendor vendor, CancellationToken ct)
    {
        await _loader.Create(vendor, ct);
        return CreatedAtAction(nameof(Get), new { id = vendor.Id }, vendor);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(string id, [FromBody] Vendor vendor, CancellationToken ct)
    {
        if (id != vendor.Id) return BadRequest(new { error = "Route id and body id do not match." });
        await _loader.Update(vendor, ct);
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id, CancellationToken ct)
    {
        await _loader.Delete(id, ct);
        return NoContent();
    }
}
