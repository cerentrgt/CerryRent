using Core.Entities;

namespace Entities.Concrete
{
    // Ad ve fiyat rezervasyon anındaki haliyle saklanır, sonraki fiyat değişikliklerinden etkilenmez.
    public class RentalExtra : IEntity
    {
        public int Id { get; set; }
        public int RentalId { get; set; }
        public string Name { get; set; }
        public int Quantity { get; set; }
        public decimal TotalPrice { get; set; }
    }
}
