using System;
using Core.Entities;

namespace Entities.Concrete
{
    public class ContactMessage : IEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Email { get; set; }
        public string Message { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
