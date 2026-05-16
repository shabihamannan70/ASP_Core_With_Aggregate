using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Sabiha_Mannan_Era_1291250.Models
{
    public class Donor
    {
        public int DonorId { get; set; }
        [Required, StringLength ( 50 ), Display ( Name = "Donor Name" )]
        public string DonorName { get; set; } = default!;
        [Required, StringLength ( 150 )]
        public string Image { get; set; } = default!;
        [Required, StringLength ( 50 )]
        public string Email { get; set; } = default!;
        [Required, StringLength ( 50 )]
        public string Phone { get; set; } = default!;
        public bool IsMember { get; set; }

        public virtual List<Donation> Donations { get; set; } = new List<Donation> ( );
    }

    // Detail Table
    public class Donation
    {
        public int DonationId { get; set; }
        [Required, Column ( TypeName = "money" )]
        public decimal Amount { get; set; }
        [Required, Column(TypeName ="date"), Display ( Name = "Donation Date" )]
        public DateTime DonationDate { get; set; }
        [ForeignKey("Donor")]
        public int DonorId { get; set; }
        public virtual Donor Donor { get; set; }
    }

    public class DonorDbContext : DbContext
    {
        public DonorDbContext ( DbContextOptions<DonorDbContext> options ) : base ( options )
        {
        }

        public DbSet<Donor> Donors { get; set; }
        public DbSet<Donation> Donations { get; set; }

        
    }
}
