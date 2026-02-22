using Microsoft.EntityFrameworkCore;
using QualityManagement.Application.Interfaces;
using QualityManagement.Domain.Entities;
using QualityManagement.Infrastructure.Persistence;

namespace QualityManagement.Infrastructure.Repositories;

public class UserRepository : IUserRepository
{
    private readonly AppDbContext _context;
    public UserRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<User?> GetByEmailAsync(string email) =>
        await _context.Users.FirstOrDefaultAsync(x => x.Email == email);

    public async Task AddAsync(User user)
    {
        _context.Users.Add(user);
        await _context.SaveChangesAsync();
    }
}