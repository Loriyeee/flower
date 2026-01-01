using System.Data.Entity;

namespace FLOWER.Models
{
    public class FlowerContext : DbContext
    {
        public DbSet<Member> Members { get; set; }
        public DbSet<Market> Markets { get; set; }
        public DbSet<ORDER> ORDERs { get; set; }
        public DbSet<HomeShow> HomeShows { get; set; }

        public DbSet<Classdiy> Classdiys { get; set; }

        public DbSet<CheckInEvent> CheckInEvents { get; set; }
        public DbSet<CheckInRecord> CheckInRecords { get; set; }
        public DbSet<CheckInWinner> CheckInWinners { get; set; }

        public DbSet<Comment> Comments { get; set; }

        public DbSet<STORE> STOREs { get; set; }

        public DbSet<CartOrder> CartOrders { get; set; }

        public DbSet<CartOrderItem> CartOrderItems { get; set; }

        public DbSet<Work> Works { get; set; }

    }
}
