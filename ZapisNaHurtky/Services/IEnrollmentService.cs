using ZapisNaHurtky.Models;
using ZapisNaHurtky.Models.DTO;

namespace ZapisNaHurtky.Services;

public interface IEnrollmentService
{
    public Task<Enrollment> AddEnrollment(EnrollmentAddDto dto, int clubId, string studentName, string UserId);
    public Task<List<EnrollmentDtoUI>?> GetEnrollments(int clubId);
    public Task<int> CountEnrollments(int clubId);
    public Task<bool?> DeleteEnrollment(int id, string userId);
}