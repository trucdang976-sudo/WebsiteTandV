using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;

namespace WebTandV.Models
{
    public class WebsiteDbContext : DbContext
    {
        // Kết nối tới SQL Server thông qua chuỗi kết nối trong Web.config
        public WebsiteDbContext() : base("name=WebsiteDbContext")
        {
            Database.SetInitializer<WebsiteDbContext>(new CreateDatabaseIfNotExists<WebsiteDbContext>());
        }

        // Các DbSet tương ứng các bảng trong database
        public DbSet<CONGTY> CONGTYs { get; set; }
        public DbSet<VIECLAM> VIECLAMs { get; set; }
        public DbSet<UNGVIEN> UNGVIENs { get; set; }
        public DbSet<CHUDE> NGANHNGHEs { get; set; }
        public DbSet<TINTUC> TINTUCs { get; set; }
        public DbSet<TAIKHOAN> TAIKHOANs { get; set; }
        public DbSet<DICHVU> DICHVUs { get; set; }
        public DbSet<UngTuyen> UngTuyens { get; set; }
        public virtual DbSet<NOPHOSO> NOPHOSO { get; set; }
        public virtual DbSet<ADMINS> ADMINs { get; set; }
        public DbSet<VisitLog> VisitLogs { get; set; }
        public DbSet<Review> Reviews { get; set; }
        public DbSet<MuaDichVu> MuaDichVus { get; set; }
        public DbSet<AdminDashboardViewModel> adminDashboardViewModels { get; set; }
        // Cấu hình quan hệ
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Review>().ToTable("Review");

            modelBuilder.Entity<VIECLAM>().ToTable("VIECLAM");

            // Một công ty có nhiều tin tuyển dụng
            modelBuilder.Entity<VIECLAM>()
                .HasRequired(t => t.CONGTY)
                .WithMany(c => c.VIECLAM)
                .HasForeignKey(t => t.MaCT)
                .WillCascadeOnDelete(false);
            // Một chủ đề có nhiều tin tuyển dụng
            modelBuilder.Entity<VIECLAM>()
                .HasRequired(t => t.CHUDE)
                .WithMany(c => c.VIECLAM)
                .HasForeignKey(t => t.MaChuDe)
                .WillCascadeOnDelete(false);
        }
    }
}