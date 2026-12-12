using System.ComponentModel.DataAnnotations;

namespace CarRentalManagement.Domain
{
    public class Vehicle : BaseDomainModel
    {
        public int Year { get; set; }
        public String? LicensePlateNumber { get; set; }
        [Range(1, int.MaxValue, ErrorMessage = "Please select a Make.")]
        public int MakeId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a Model.")]
        public int ModelId { get; set; }

        [Range(1, int.MaxValue, ErrorMessage = "Please select a Colour.")]
        public int ColourId { get; set; }

    }   
}
