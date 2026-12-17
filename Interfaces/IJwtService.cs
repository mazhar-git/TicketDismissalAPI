using TicketDismissalAPI.Models;

namespace TicketDismissalAPI.Interfaces
{
    public interface IJwtService
    {
        string GenerateToken(User user);
        string GenerateStudentToken(Student student);   // ← add
        string GenerateStudentSetupToken(Student student, int studentCourseId);
    }
}
