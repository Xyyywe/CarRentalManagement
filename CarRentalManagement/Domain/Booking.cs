using System.ComponentModel.DataAnnotations;

namespace CarRentalManagement.Domain
{
    public class Booking : BaseDomainModel
    {
        public DateTime DateIn { get; set; }
        public DateTime DateOut { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Please select a Vehicle.")]
        public int VehicleId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a Customer.")]
        public int CustomerId { get; set; }
    }
}
