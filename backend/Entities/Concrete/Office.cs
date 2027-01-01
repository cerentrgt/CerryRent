using Core.Entities;

namespace Entities.Concrete
{
    public class Office : IEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string City { get; set; }
        public string Address { get; set; }
        public string Phone { get; set; }
        public string WorkingHours { get; set; }
    }
}
