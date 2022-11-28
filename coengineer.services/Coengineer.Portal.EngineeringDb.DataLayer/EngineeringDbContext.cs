using Coengineer.Portal.Core;
using Coengineer.Portal.Shared;
using Microsoft.EntityFrameworkCore;

namespace Coengineer.Portal.EngineeringDb.DataLayer
{
    public class EngineeringDbContext : DbContextBase
    {
        public DbSet<Project> Projects { get; set; }
        public DbSet<Device> Devices { get; set; }
        public DbSet<DeviceModel> DeviceModels { get; set; }
        public DbSet<DeviceReferenceDocument> DeviceReferenceDocuments { get; set; }
        public DbSet<DeviceTypeIo> DeviceTypeIos { get; set; }
        public DbSet<DeviceType> DeviceTypes { get; set; }
        public DbSet<Tag> Tags { get; set; }
        public DbSet<FailState> FailStates { get; set; }
        public DbSet<JunctionBoxNumber> JunctionBoxNumbers { get; set; }
        public DbSet<Manufacturer> Manufacturers { get; set; }
        public DbSet<NatureOfSignal> NatureOfSignals { get; set; }
        public DbSet<ReferenceDocument> ReferenceDocuments { get; set; }
        public DbSet<ReferenceDocumentType> ReferenceDocumentTypes { get; set; }
        public DbSet<ServiceBank> ServiceBanks { get; set; }
        public DbSet<ServiceTrain> ServiceTrains { get; set; }
        public DbSet<ServiceZone> ServiceZones { get; set; }
        public DbSet<SkidNumber> SkidNumbers { get; set; }
        public DbSet<StandNumber> StandNumbers { get; set; }
        public DbSet<SubsystemCode> SubsystemCodes { get; set; }
        public DbSet<SystemCode> SystemCodes { get; set; }
        public DbSet<Cable> Cables { get; set; }

        public EngineeringDbContext(
            DbContextOptions<DbContextBase> options)
            : base(options)
        {
        }

        public EngineeringDbContext(IDbConfig dbConfig, IUserContext userContext)
            : base(dbConfig, userContext)
        {
        }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
            base.OnConfiguring(optionsBuilder);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }
}
