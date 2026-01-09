using Microsoft.EntityFrameworkCore;

namespace ASP.NET_Core_Web_API.Models
{
    public class DonationDBContext :DbContext
    {
        public DonationDBContext(DbContextOptions<DonationDBContext>options) : base(options)
        {
             
        }
        public DbSet<DCandidate> DCandidates { get; set; }
    }
}
