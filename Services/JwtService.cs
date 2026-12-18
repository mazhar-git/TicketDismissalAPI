using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TicketDismissalAPI.Interfaces;
using TicketDismissalAPI.Models;
using TicketDismissalAPI.Security;

namespace TicketDismissalAPI.Services
{
    public class JwtService : IJwtService
    {
        private readonly JwtSettings _jwtSettings;

        public JwtService(IOptions<JwtSettings> jwtSettings)
        {
            _jwtSettings = jwtSettings.Value;
        }

        public string GenerateToken(User user)
        {
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.UserId.ToString()),
                new(JwtRegisteredClaimNames.Email, user.vEmail),

                new(ClaimTypes.NameIdentifier, user.UserId.ToString()),
                new(ClaimTypes.Name, $"{user.vName}"),
                new(ClaimTypes.Email, user.vEmail),

                new(ClaimTypes.Role, user.vRoleID.ToString()),
                // Added after the numeric role so existing FindFirst(Role) logic is unchanged.
                new(ClaimTypes.Role, "Admin")
            };

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));

            var credentials =
                new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256);

            var expires =
                DateTime.UtcNow.AddMinutes(
                    _jwtSettings.ExpiryMinutes);

            var token =
                new JwtSecurityToken(
                    issuer: _jwtSettings.Issuer,
                    audience: _jwtSettings.Audience,
                    claims: claims,
                    expires: expires,
                    signingCredentials: credentials);

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }

        public string GenerateStudentToken(Student student)
        {
            return GenerateStudentToken(student, "Student");
        }

        public string GenerateStudentSetupToken(Student student, int studentCourseId)
        {
            return GenerateStudentToken(student, "StudentSetup", studentCourseId);
        }

        private string GenerateStudentToken(
            Student student,
            string role,
            int? studentCourseId = null)
        {
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, student.StudentId.ToString()),
                new(JwtRegisteredClaimNames.Email, student.nEmail),
                new(ClaimTypes.NameIdentifier, student.StudentId.ToString()),
                new(ClaimTypes.Name, $"{student.vFirstName} {student.vLastName}".Trim()),
                new(ClaimTypes.Email, student.nEmail),
                new(ClaimTypes.Role, role),
                new("studentId", student.StudentId.ToString())
            };

            if (studentCourseId.HasValue)
                claims.Add(new Claim("studentCourseId", studentCourseId.Value.ToString()));

            var key = new SymmetricSecurityKey(
                Encoding.UTF8.GetBytes(_jwtSettings.SecretKey));

            var credentials =
                new SigningCredentials(
                    key,
                    SecurityAlgorithms.HmacSha256);

            var expires =
                DateTime.UtcNow.AddMinutes(
                    _jwtSettings.ExpiryMinutes);

            var token =
                new JwtSecurityToken(
                    issuer: _jwtSettings.Issuer,
                    audience: _jwtSettings.Audience,
                    claims: claims,
                    expires: expires,
                    signingCredentials: credentials);

            return new JwtSecurityTokenHandler()
                .WriteToken(token);
        }
    }
}
