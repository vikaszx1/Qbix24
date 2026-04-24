using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QbixAssets24.Helpers;
using QbixAssets24.Models;

namespace QbixAssets24.Controllers;

[ApiController]
[Route("api/[controller]")]
public abstract class CrudController<TEntity> : ControllerBase where TEntity : class
{
    protected readonly Qbix24Context _context;
    protected readonly EmailHelper _emailHelper;

    protected CrudController(Qbix24Context context, EmailHelper emailHelper)
    {
        _context = context;
        _emailHelper = emailHelper;
    }

    protected abstract decimal GetKey(TEntity entity);
    protected abstract void PrepareForCreate(TEntity entity);
    protected abstract void ApplyUpdate(TEntity existing, TEntity incoming);

    // Flag to control email on GetAll — false by default for all controllers.
    // Override this property to true in any controller where you want
    // an email sent when GetAll is called.
    protected virtual bool SendEmailOnGetAll => false;
    protected virtual string GetAllEmailRecipient => "";
    protected virtual string GetAllEmailRecipientName => "";
    protected virtual string GetAllEntityType => typeof(TEntity).Name;

    [HttpGet]
    public async Task<IActionResult> GetAll(int page = 1, int pageSize = 10)
    {
        var set = _context.Set<TEntity>();
        var total = await set.CountAsync();
        var data = await set.Skip((page - 1) * pageSize).Take(pageSize).ToListAsync();

        if (SendEmailOnGetAll)
        {
            try
            {
                await _emailHelper.SendEmailAsync(
                    toEmail: GetAllEmailRecipient,
                    toName: GetAllEmailRecipientName,
                    entityType: GetAllEntityType,
                    entityId: "ALL",
                    fromStatus: "-",
                    toStatus: "Fetched",
                    actorName: "System"
                );
            }
            catch (Exception ex)
            {
                // Email failed — log the reason without breaking the API response
                Console.WriteLine($"[EmailHelper Error] {ex.Message}");
            }
        }

        return Ok(new
        {
            TotalRecords = total,
            Page = page,
            PageSize = pageSize,
            TotalPages = (int)Math.Ceiling((double)total / pageSize),
            Data = data
        });
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetById(decimal id)
    {
        var item = await _context.Set<TEntity>().FindAsync(id);
        if (item == null) return NotFound();
        return await BuildGetByIdResponse(item, id);
    }

    protected virtual Task<IActionResult> BuildGetByIdResponse(TEntity item, decimal id)
        => Task.FromResult<IActionResult>(Ok(item));

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] TEntity model)
    {
        PrepareForCreate(model);
        _context.Set<TEntity>().Add(model);
        await _context.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = GetKey(model) }, model);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Update(decimal id, [FromBody] TEntity model)
    {
        if (id != GetKey(model)) return BadRequest();

        var entity = await _context.Set<TEntity>().FindAsync(id);
        if (entity == null) return NotFound();

        ApplyUpdate(entity, model);
        await _context.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(decimal id)
    {
        var item = await _context.Set<TEntity>().FindAsync(id);
        if (item == null) return NotFound();
        _context.Set<TEntity>().Remove(item);
        await _context.SaveChangesAsync();
        return NoContent();
    }
}
