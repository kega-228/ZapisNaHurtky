using Microsoft.EntityFrameworkCore;
using ZapisNaHurtky.Models;
using ZapisNaHurtky.Models.DTO;

namespace ZapisNaHurtky.Services;

public class ClubService(ApiDbContext context) : IClubService
{
    public async Task<List<Club>> GetClubs(string? category, DayOfWeek? day, bool onlyFree, int page, int pageSize)
    {
        var query = context.Clubs.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(category))
            query = query.Where(c => c.Category == category);

        if (day.HasValue)
            query = query.Where(c => c.DayOfWeek == day.Value);

        if (onlyFree)
            query = query.Where(c => context.Enrollments.Count(e => e.ClubId == c.Id) < c.Capacity);

        return await query
            .OrderBy(c => c.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
    }

    public async Task<Club> GetClub(int id)
    {
        var club = await context.Clubs.AsNoTracking().FirstOrDefaultAsync(c => c.Id == id);
        if (club == null) return null;
        return club;
    }

    public async Task<Club> AddClub(ClubDto clubDto)
    {
        var club = new Club
        {
            Name = clubDto.Name,
            Capacity = clubDto.Capacity,
            Category = clubDto.Category,
            DayOfWeek = clubDto.DayOfWeek,
        };
        context.Clubs.Add(club);
        await context.SaveChangesAsync();
        return club;
    }

    public async Task<Club> UpdateClub(ClubDto club, int id)
    {
        var exists = await context.Clubs.AnyAsync(c => c.Id == id);
        if (!exists) return null;
        var taken = await context.Enrollments.CountAsync(e => e.ClubId == id);
        if (club.Capacity < taken)
            throw new InvalidOperationException("Capacity is too small");
        var clubToUpdate = new Club
        {
            Id = id,
            Name = club.Name,
            Capacity = club.Capacity,
            Category = club.Category,
            DayOfWeek = club.DayOfWeek,
        };
        context.Clubs.Update(clubToUpdate);
        await context.SaveChangesAsync();
        return clubToUpdate;
    }

    public async Task<bool> DeleteClub(int id)
    {
        var club = await context.Clubs.FirstOrDefaultAsync(c => c.Id == id);
        if (club == null) return false;
        context.Clubs.Remove(club);
        await context.SaveChangesAsync();
        return true;
    }
    
    public async Task<List<Club>> GetPopularClubs()
    {
        return await context.Clubs
            .AsNoTracking()
            .OrderByDescending(c => context.Enrollments.Count(e => e.ClubId == c.Id))
            .ThenBy(c => c.Id)
            .Take(3)
            .ToListAsync();
    }
}