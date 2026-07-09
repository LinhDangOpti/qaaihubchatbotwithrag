using System;
using EnumsNET;
using Ericsson.Core.Business.RecentlyChangedContent;
using Ericsson.Core.Models.Entities;
using Ericsson.Core.Models.ViewModels.Entities;
using Microsoft.EntityFrameworkCore;

namespace Ericsson.Infrastructure.Data
{
    public class EriDbContext : DbContext
    {
        public EriDbContext(DbContextOptions<EriDbContext> options) : base(options)
        {
        }

        public virtual DbSet<RecentlyChangedContent> RecentlyChangedContents { get; set; }
        public virtual DbSet<CacheToBePurged> CacheToBePurgeds { get; set; }
        public virtual DbSet<EridocDownloadHistory> EridocDownloadHistory { get; set; }
        public virtual DbSet<TokenCache> TokenCaches { get; set; }
        public virtual DbSet<NewlyPublishedBlock> NewlyPublishedBlocks { get; set; }
        public virtual DbSet<MarketplaceFeature> MarketplaceFeatures { get; set; }
        public virtual DbSet<MarketplaceFeatureValue> MarketplaceFeatureValues { get; set; }
        public virtual DbSet<MarketplaceProductFeatureValue> MarketplaceProductFeatureValues { get; set; }
        public virtual DbSet<MarketplaceProductFeatureFilterModel> MarketplaceProductFeatureFilterModels { get; set; }
        public virtual DbSet<FeedbackReport> FeedbackReports { get; set; }
        public virtual DbSet<HostnameMapping> HostnameMappings { get; set; }
        public virtual DbSet<PrioritizedLandingPage> PrioritizedLandingPages { get; set; }
        public virtual DbSet<EricssonLog> EricssonLogs { get; set; }
        public virtual DbSet<EricssonApiStatusLog> EricssonApiStatusLogs { get; set; }
        public virtual DbSet<RAppFilter> RAppFilter { get; set; }
        public virtual DbSet<RAppFilterValue> RAppFilterValue { get; set; }
        public virtual DbSet<RAppProductFilterValue> RAppProductFilterValue { get; set; }
        

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<EridocDownloadHistory>().ToTable("EridocDownloadHistory", "eri");
            modelBuilder.Entity<MarketplaceProductFeatureFilterModel>().HasNoKey();
            modelBuilder.Entity<PrioritizedLandingPage>()
                .ToTable("PrioritizedLandingPage", Schemas.Eri)
                .HasKey(x => new { x.ContentId, x.ContentLanguage });

            modelBuilder.Entity<RecentlyChangedContent>(builder =>
            {
                builder.Property(p => p.ContentEventType).HasConversion(p => p.AsString(),
                    dbValue => Enum.Parse<ContentEventType>(dbValue));
                
                builder.Property(p => p.TriggerDevice).HasConversion(p => p.AsString(),
                    dbValue => Enum.Parse<ContentDeviceType>(dbValue));
                
                builder.Property(p => p.ContentType)
                    .HasConversion(p => p.AsString(), dbValue => Enum.Parse<ContentType>(dbValue));
            });
        }
    }
}