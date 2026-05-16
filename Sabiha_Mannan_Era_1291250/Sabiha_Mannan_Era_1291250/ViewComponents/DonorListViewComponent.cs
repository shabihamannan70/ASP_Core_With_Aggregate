using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sabiha_Mannan_Era_1291250.Models;
using System.Threading.Tasks;

namespace Sabiha_Mannan_Era_1291250.ViewComponents
{
    public class DonorListViewComponent : ViewComponent
    {
        private readonly DonorDbContext _context;

        public DonorListViewComponent ( DonorDbContext context )
        {
            _context = context;
        }

        public async Task<IViewComponentResult> InvokeAsync ( )
        {
           
            var donors = await _context.Donors
                                .Include ( d => d.Donations )
                                .OrderByDescending ( d => d.DonorId )
                                .ToListAsync ( );

            return View ( donors );
        }
    }
}