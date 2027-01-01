using Core.Entities;

namespace Entities.Concrete
{
    // Kiralamaya eklenebilen ücretli hizmet: bebek koltuğu, ek sürücü vb.
    public class Extra : IEntity
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        // false ise ücret kiralama başına bir kez alınır.
        public bool IsPerDay { get; set; }
        public int MaxQuantity { get; set; }
    }
}
