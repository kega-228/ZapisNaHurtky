using Microsoft.EntityFrameworkCore;
using ZapisNaHurtky.Models;
using ZapisNaHurtky.Models.DTO;
namespace ZapisNaHurtky.Services;

public class EnrollmentService(ApiDbContext context) : IEnrollmentService
{
    public async Task<Enrollment> AddEnrollment(EnrollmentAddDto dto, int clubId, string studentName, string UserId)
    {
        var club = await context.Clubs.FindAsync(clubId);
        if (club == null) return null;

        var alreadyEnrolled = await context.Enrollments.AnyAsync(e => e.ClubId == clubId && e.StudentName == studentName && e.Grade == dto.Grade);
        if (alreadyEnrolled)
            throw new InvalidOperationException("Already enrolled");
        var taken = await context.Enrollments.CountAsync(e => e.ClubId == clubId);
        if (taken >= club.Capacity)
            throw new InvalidOperationException("Not enough capacity");
        
        var enrollment = new Enrollment
        {
            ClubId = clubId,
            StudentName = studentName,
            Grade = dto.Grade,
            CreatedAt = DateTime.Now
        };
        context.Enrollments.Add(enrollment);
        await context.SaveChangesAsync();
        return enrollment;
    }

    public async Task<List<EnrollmentDtoUI>?> GetEnrollments(int clubId)
    {
        if (!await context.Clubs.AnyAsync(c => c.Id == clubId)) return null; // 404

        return await context.Enrollments
            .Where(e => e.ClubId == clubId)
            .Select(e => new EnrollmentDtoUI
            {
                ClubName = e.Club.Name,
                StudentName = e.StudentName,
                Grade = e.Grade
            })
            .ToListAsync();
    }
    public async Task<int> CountEnrollments(int clubId) =>
        await context.Enrollments.CountAsync(e => e.ClubId == clubId);
    
    public async Task<bool?> DeleteEnrollment(int id, string userId)
    {
        var enrollment = await context.Enrollments.FindAsync(id);
        if (enrollment == null) return null;
        if (enrollment.UserId != userId) return false;

        context.Enrollments.Remove(enrollment);
        await context.SaveChangesAsync();
        return true;
    }
}