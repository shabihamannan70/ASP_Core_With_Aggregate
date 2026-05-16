using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sabiha_Mannan_Era_1291250.Models.ViewModel
{
    public class DonorVM
    {
        public int DonorId { get; set; }

        [Required ( ErrorMessage = "Donor Name is required" ), StringLength ( 50 )]
        [Display ( Name = "Donor Name" )]
        public string DonorName { get; set; } = default!;

        [StringLength ( 150 )]
        public string? Image { get; set; } // Database path er jonno

        [Display ( Name = "Donor Image" )]
        public IFormFile? PictureFile { get; set; } // File upload er jonno

        [Required ( ErrorMessage = "Email is required" ), StringLength ( 50 )]
        [EmailAddress ( ErrorMessage = "Invalid Email Address" )]
        public string Email { get; set; } = default!;

        [Required ( ErrorMessage = "Phone number is required" ), StringLength ( 50 )]
        public string Phone { get; set; } = default!;

        [Display ( Name = "Is Member?" )]
        public bool IsMember { get; set; }

        // List-ti ekhane initialize kora hoyeche jeno NullReferenceException na hoy
        public List<DonationVM> Donations { get; set; } = new List<DonationVM> ( );

        // --- Detail Table ViewModel ---
        public class DonationVM
        {
            public int DonationId { get; set; }

            [Required ( ErrorMessage = "Amount is required" )]
            [Column ( TypeName = "money" )]
            public decimal Amount { get; set; }

            [Required ( ErrorMessage = "Date is required" )]
            [Column ( TypeName = "date" )]
            [Display ( Name = "Donation Date" )]
            [DataType ( DataType.Date )]
            public DateTime DonationDate { get; set; }
        }
    }
}