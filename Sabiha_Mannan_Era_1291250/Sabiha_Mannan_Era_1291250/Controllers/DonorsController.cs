using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Sabiha_Mannan_Era_1291250.Models;
using Sabiha_Mannan_Era_1291250.Models.ViewModel;
using System.Text.Json;

namespace Sabiha_Mannan_Era_1291250.Controllers
{
    public class DonorsController : Controller
    {
        private readonly DonorDbContext _context;
        private readonly IWebHostEnvironment _env;

        public DonorsController ( DonorDbContext context, IWebHostEnvironment env )
        {
            _context = context;
            _env = env;
        }

        public async Task<IActionResult> Index ()
        {
            var donors = await _context.Donors
                .Include(d => d.Donations)
                .OrderByDescending(d => d.DonorId)
                .ToListAsync();

            return View(donors);
        }
        


        [HttpGet]
        public IActionResult Create ( )
        {
            var model = new DonorVM ( );//Creating an object of vm

            if (model.Donations == null)
            {
                model.Donations = new List<DonorVM.DonationVM> ( );
            }

            model.Donations.Add ( new DonorVM.DonationVM { DonationDate = DateTime.Today } );//For generate a default row  

            return View ( model );
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create ( DonorVM vm )
        {
            if (ModelState.IsValid)
            {
                string fileName = "no-image.jpg";
                if (vm.PictureFile != null)
                {
                    fileName = Guid.NewGuid ( ).ToString ( ) + Path.GetExtension ( vm.PictureFile.FileName );
                    string uploadPath = Path.Combine ( _env.WebRootPath, "images", fileName );
                    using (var stream = new FileStream ( uploadPath, FileMode.Create ))
                    {
                        await vm.PictureFile.CopyToAsync ( stream );
                    }
                }

                // Serialization-er somoy Amount ebong DonationDate property jeno thik thake
                string donationsJson = System.Text.Json.JsonSerializer.Serialize ( vm.Donations );

                try
                {
                    await _context.Database.ExecuteSqlInterpolatedAsync ( $@"
            EXEC spManageDonor 
                @Action = 'INSERT', 
                @DonorName = {vm.DonorName}, 
                @Image = {fileName}, 
                @Email = {vm.Email}, 
                @Phone = {vm.Phone}, 
                @IsMember = {vm.IsMember}, 
                @DonationsJson = {donationsJson}" );

                    return RedirectToAction ( nameof ( Index ) );
                }
                catch (Exception ex)
                {
                    // Error hole View-te message dekhano
                    ModelState.AddModelError ( "", "Database Error: " + ex.Message );
                }
            }
            return View ( vm );
        }


        [HttpGet]
        public async Task<IActionResult> Edit (int id)
        {
            // Database theke Donor ebong tar shob Donations niye asha
            var donor = await _context.Donors
                .Include(d => d.Donations)
                .FirstOrDefaultAsync(x => x.DonorId == id);

            if( donor == null ) return NotFound();

            // 2. Data-ke ViewModel-e Map kora (Manual Mapping)
            var vm = new DonorVM
            {
                DonorId = donor.DonorId,
                DonorName = donor.DonorName,
                Email = donor.Email,
                Phone = donor.Phone,
                IsMember = donor.IsMember,
                Image = donor.Image, // Puron image path rakhar jonno
                Donations = donor.Donations.Select(d => new DonorVM.DonationVM
                {
                    DonationId = d.DonationId,
                    Amount = d.Amount,
                    DonationDate = d.DonationDate
                }).ToList()
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit (DonorVM vm)
        {
            if( ModelState.IsValid )
            {
                string fileName = vm.Image; // Default-e puron image-ti thakbe

                if( vm.PictureFile != null )
                {
                    fileName = Guid.NewGuid().ToString() + Path.GetExtension(vm.PictureFile.FileName);
                    string uploadPath = Path.Combine(_env.WebRootPath, "images", fileName);
                    using( var stream = new FileStream(uploadPath, FileMode.Create) )
                    {
                        await vm.PictureFile.CopyToAsync(stream);
                    }
                }

                //  Donations List-ke JSON-e convert kora (Stored Procedure-er jonno)
                string donationsJson = JsonSerializer.Serialize(vm.Donations);

                await _context.Database.ExecuteSqlInterpolatedAsync($@"
            EXEC spManageDonor 
                @Action = 'UPDATE', 
                @DonorId = {vm.DonorId},
                @DonorName = {vm.DonorName}, 
                @Image = {fileName}, 
                @Email = {vm.Email}, 
                @Phone = {vm.Phone}, 
                @IsMember = {vm.IsMember}, 
                @DonationsJson = {donationsJson}");

                return RedirectToAction(nameof(Index));
            }

            return View(vm);
        }


        public async Task<IActionResult> Delete (int id)
        {
            try
            {

                await _context.Database.ExecuteSqlInterpolatedAsync($@"
            EXEC spManageDonor @Action = 'DELETE', @DonorId = {id}");

                // 2. Delete hoye gele Index page-e phire jaba
                return RedirectToAction(nameof(Index));
            }
            catch( Exception ex )
            {
                // Kono error hole (jemon foreign key constraint) seta handle kora
                return BadRequest("Error deleting donor: " + ex.Message);
            }
        }


        public async Task<IActionResult> Aggregate (DateTime? searchDate)
        {
            // Jodi searchDate null hoy, tobe default 'Today' set korbe
            DateTime targetDate = searchDate ?? DateTime.Today;
            ViewBag.SelectedDate = targetDate.ToString("yyyy-MM-dd");

            // Query: Shudhu oi nirdishto diner shob data grouping hobe
            var dailySummary = await _context.Donations
                .Where(d => d.DonationDate.Date == targetDate.Date)
                .GroupBy(d => d.DonationDate)
                .Select(g => new
                {
                    Date = g.Key,
                    DonorCount = g.Select(x => x.DonorId).Distinct().Count(), // Koyjon unique donor
                    
                    MinAmount = g.Min(x => x.Amount),
                    MaxAmount = g.Max(x => x.Amount),
                    TotalSum = g.Sum(x => x.Amount),
                    AverageAmount = g.Average(x => x.Amount)
                })
                .FirstOrDefaultAsync(); // Ekta diner summary ashbe

            return View(dailySummary);
        }
    }
}
