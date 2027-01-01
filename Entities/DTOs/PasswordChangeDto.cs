using Core.Entities;

namespace Entities.DTOs
{
    public class PasswordChangeDto : IDto
    {
        public string OldPassword { get; set; }
        public string NewPassword { get; set; }
    }
}
