using Microsoft.EntityFrameworkCore;
using Veterinaria.Domain.Entities;
using Veterinaria.Domain.Interface;
using Veterinaria.Infrastructure.Data;

namespace Veterinaria.Infrastructure.Repositories;

public class MedicamentoRepository : IMedicamentoInterface
{
    private readonly ApplicationDbContext _context;

    public MedicamentoRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Medicamento?> GetByIdAsync(int id)
    {
        return await _context.Medicamentos.FindAsync(id);
    }

    public async Task<IEnumerable<Medicamento>> GetByConsultaIdAsync(int consultaId)
    {
        return await _context.Medicamentos
            .Where(m => m.ConsultaId == consultaId)
            .ToListAsync();
    }

    public async Task AddAsync(Medicamento medicamento)
    {
        await _context.Medicamentos.AddAsync(medicamento);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var med = await _context.Medicamentos.FindAsync(id);
        if (med != null)
        {
            _context.Medicamentos.Remove(med);
            await _context.SaveChangesAsync();
        }
    }
}
