using HadisDAL.Data;
using HadisDAL.Models;
using Microsoft.EntityFrameworkCore;

namespace HadisDAL.Repositories;

public class RegistrationRepository(AppDbContext dbContext) : IRegistrationRepository
{
    public async Task<IEnumerable<Registration>> GetAllRegistrations()
    {
        return await dbContext.Registrations
            .AsNoTracking()
            .ToListAsync();
    }

    public async Task<Registration?> GetRegistrationById(int id)
    {
        return await dbContext.Registrations
            .AsNoTracking()
            .FirstOrDefaultAsync(r => r.Id == id);
    }

    public async Task<Registration> AddRegistration(Registration registration)
    {
        dbContext.Registrations.Add(registration);
        await dbContext.SaveChangesAsync();
        return registration;
    }
}