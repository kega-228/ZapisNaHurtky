using ZapisNaHurtky.Models;
using ZapisNaHurtky.Models.DTO;

namespace ZapisNaHurtky.Services;

public interface IClubService
{
    public Task<List<Club>> GetClubs(string? category, DayOfWeek? day, bool onlyFree, int page, int pageSize);
    public Task<Club> GetClub(int id);
    public Task<Club> AddClub(ClubDto clubDto);
    public Task<Club> UpdateClub(ClubDto club, int id);
    public Task<bool> DeleteClub(int id);
    public Task<List<Club>> GetPopularClubs();
}