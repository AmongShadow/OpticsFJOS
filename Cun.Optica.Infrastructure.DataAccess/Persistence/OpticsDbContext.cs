using Cun.Optica.Core.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Cun.Optica.Infrastructure.DataAccess.Persistence
{
    public class OpticsDbContext : DbContext
    {
        public OpticsDbContext(DbContextOptions<OpticsDbContext> options)
            : base(options)
        {
        }

        public DbSet<DocumentTypes> DocumentTypes { get; set; }
        public DbSet<Genders> Genders { get; set; }
        public DbSet<GlassesTypes> GlassesTypes { get; set; }
        public DbSet<Invoices> Invoices { get; set; }
        public DbSet<LensTypes> LensTypes { get; set; }
        public DbSet<LinkageTypes> LinkageTypes { get; set; }
        public DbSet<MaritalStatuses> MaritalStatuses { get; set; }
        public DbSet<Patients> Patients { get; set; }
        public DbSet<PaymentMethods> PaymentMethods { get; set; }
        public DbSet<Prescriptions> Prescriptions { get; set; }
        public DbSet<ProductImages> ProductImages { get; set; }
        public DbSet<Profiles> Profiles { get; set; }
        public DbSet<Relationships> Relationships { get; set; }
        public DbSet<Users> Users { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<DocumentTypes>(entity =>
            {
                entity.HasKey(e => e.IdDocumentType);

                entity.Property(e => e.IdDocumentType)
                    .HasColumnName("IdDocumentType")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Name)
                    .HasColumnName("Name");

                entity.Property(e => e.Status)
                    .HasColumnName("Status");
            });

            modelBuilder.Entity<Genders>(entity =>
            {
                entity.HasKey(e => e.IdGender);

                entity.Property(e => e.IdGender)
                    .HasColumnName("IdGender")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Name)
                    .HasColumnName("Name");

                entity.Property(e => e.Status)
                   .HasColumnName("Status");
            });

            modelBuilder.Entity<GlassesTypes>(entity =>
            {
                entity.HasKey(e => e.IdGlassesType);

                entity.Property(e => e.IdGlassesType)
                    .HasColumnName("IdGlassesType")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Name)
                    .HasColumnName("Name");

                entity.Property(e => e.Description)
                    .HasColumnName("Description");

                entity.Property(e => e.Price)
                    .HasColumnName("Price");

                entity.Property(e => e.Status)
                   .HasColumnName("Status");

                entity.HasOne(p => p.ProductImages)
                    .WithMany()
                    .HasForeignKey(p => p.IdGlassesType)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Invoices>(entity =>
            {
                entity.HasKey(e => e.IdInvoice);

                entity.Property(e => e.IdInvoice)
                    .HasColumnName("IdInvoice")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.IdPatient)
                    .HasColumnName("IdPatient");

                entity.Property(e => e.IdPrescription)
                    .HasColumnName("IdPrescription");

                entity.Property(e => e.IdLensType)
                    .HasColumnName("IdLensType");

                entity.Property(e => e.IdGlassesType)
                    .HasColumnName("IdGlassesType");

                entity.Property(e => e.TotalAmount)
                    .HasColumnName("TotalAmount");

                entity.Property(e => e.ConsultationFee)
                    .HasColumnName("ConsultationFee");

                entity.Property(e => e.IdPaymentMethod)
                    .HasColumnName("IdPaymentMethod");

                entity.Property(e => e.PaymentProofImage)
                   .HasColumnName("PaymentProofImage");

                entity.Property(e => e.ImageType)
                    .HasColumnName("ImageType");

                entity.Property(e => e.CreateDate)
                    .HasColumnName("CreateDate");

                entity.Property(e => e.ModifyDate)
                    .HasColumnName("ModifyDate");

                entity.HasOne(p => p.Patients)
                    .WithMany()
                    .HasForeignKey(p => p.IdPatient)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.Prescriptions)
                    .WithMany()
                    .HasForeignKey(p => p.IdPrescription)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.LensTypes)
                    .WithMany()
                    .HasForeignKey(p => p.IdLensType)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.GlassesTypes)
                    .WithMany()
                    .HasForeignKey(p => p.IdGlassesType)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.PaymentMethods)
                   .WithMany()
                   .HasForeignKey(p => p.IdPaymentMethod)
                   .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<LensTypes>(entity =>
            {
                entity.HasKey(e => e.IdLensType);

                entity.Property(e => e.IdLensType)
                    .HasColumnName("IdLensType")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Name)
                    .HasColumnName("Name");

                entity.Property(e => e.Description)
                    .HasColumnName("Description");

                entity.Property(e => e.Price)
                    .HasColumnName("Price");

                entity.Property(e => e.Status)
                   .HasColumnName("Status");

                entity.HasOne(p => p.ProductImages)
                    .WithMany()
                    .HasForeignKey(p => p.IdLensType)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<LinkageTypes>(entity =>
            {
                entity.HasKey(e => e.IdLinkageType);

                entity.Property(e => e.IdLinkageType)
                    .HasColumnName("IdLinkageType")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Name)
                    .HasColumnName("Name");

                entity.Property(e => e.Status)
                   .HasColumnName("Status");
            });

            modelBuilder.Entity<MaritalStatuses>(entity =>
            {
                entity.HasKey(e => e.IdMaritalStatus);

                entity.Property(e => e.IdMaritalStatus)
                    .HasColumnName("IdMaritalStatus")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Name)
                    .HasColumnName("Name");

                entity.Property(e => e.Status)
                   .HasColumnName("Status");
            });

            modelBuilder.Entity<Patients>(entity =>
            {
                entity.HasKey(e => e.IdPatient);

                entity.Property(e => e.IdPatient)
                    .HasColumnName("IdPatient")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Age)
                    .HasColumnName("Age");

                entity.Property(e => e.Eps)
                    .HasColumnName("Eps");

                entity.Property(e => e.Phone)
                   .HasColumnName("Phone");

                entity.Property(e => e.Address)
                    .HasColumnName("Address");

                entity.Property(e => e.IdUser)
                    .HasColumnName("IdUser");

                entity.Property(e => e.BirthDate)
                    .HasColumnName("BirthDate");

                entity.Property(e => e.IdGender)
                    .HasColumnName("IdGender");

                entity.Property(e => e.IdMaritalStatus)
                    .HasColumnName("IdMaritalStatus");

                entity.Property(e => e.Occupation)
                    .HasColumnName("Occupation");

                entity.Property(e => e.CompanionName)
                    .HasColumnName("CompanionName");

                entity.Property(e => e.CompanionPhone)
                    .HasColumnName("CompanionPhone");

                entity.Property(e => e.ResponsibleName)
                    .HasColumnName("ResponsibleName");

                entity.Property(e => e.ResponsiblePhone)
                    .HasColumnName("ResponsiblePhone");

                entity.Property(e => e.IdResponsibleRelationship)
                    .HasColumnName("IdResponsibleRelationship");

                entity.Property(e => e.IdLinkageType)
                    .HasColumnName("IdLinkageType");

                entity.Property(e => e.CreateDate)
                    .HasColumnName("CreateDate");

                entity.Property(e => e.ModifyDate)
                    .HasColumnName("ModifyDate");

                entity.HasOne(p => p.Users)
                    .WithMany()
                    .HasForeignKey(p => p.IdUser)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.Genders)
                    .WithMany()
                    .HasForeignKey(p => p.IdGender)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.MaritalStatuses)
                    .WithMany()
                    .HasForeignKey(p => p.IdMaritalStatus)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.LinkageTypes)
                    .WithMany()
                    .HasForeignKey(p => p.IdLinkageType)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.Relationships)
                    .WithMany()
                    .HasForeignKey(p => p.IdResponsibleRelationship)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<PaymentMethods>(entity =>
            {
                entity.HasKey(e => e.IdPaymentMethod);

                entity.Property(e => e.IdPaymentMethod)
                    .HasColumnName("IdPaymentMethod")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Name)
                    .HasColumnName("Name");

                entity.Property(e => e.Status)
                   .HasColumnName("Status");
            });

            modelBuilder.Entity<Prescriptions>(entity =>
            {
                entity.HasKey(e => e.IdPrescription);

                entity.Property(e => e.IdPrescription)
                    .HasColumnName("IdPrescription")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.IdPatient)
                    .HasColumnName("IdPatient");

                entity.Property(e => e.RightEyeSphereFar)
                    .HasColumnName("RightEyeSphereFar");

                entity.Property(e => e.LeftEyeSphereFar)
                    .HasColumnName("LeftEyeSphereFar");

                entity.Property(e => e.RightEyeCylinderFar)
                    .HasColumnName("RightEyeCylinderFar");

                entity.Property(e => e.LeftEyeCylinderFar)
                    .HasColumnName("LeftEyeCylinderFar");

                entity.Property(e => e.RightEyeAxisFar)
                    .HasColumnName("RightEyeAxisFar");

                entity.Property(e => e.LeftEyeAxisFar)
                    .HasColumnName("LeftEyeAxisFar");

                entity.Property(e => e.RightEyeVisualAcuityFar)
                    .HasColumnName("RightEyeVisualAcuityFar");

                entity.Property(e => e.LeftEyeVisualAcuityFar)
                    .HasColumnName("LeftEyeVisualAcuityFar");

                entity.Property(e => e.RightEyeSphereNear)
                    .HasColumnName("RightEyeSphereNear");

                entity.Property(e => e.LeftEyeSphereNear)
                    .HasColumnName("LeftEyeSphereNear");

                entity.Property(e => e.RightEyeCylinderNear)
                    .HasColumnName("RightEyeCylinderNear");

                entity.Property(e => e.LeftEyeCylinderNear)
                    .HasColumnName("LeftEyeCylinderNear");

                entity.Property(e => e.RightEyeAxisNear)
                    .HasColumnName("RightEyeAxisNear");

                entity.Property(e => e.LeftEyeAxisNear)
                    .HasColumnName("LeftEyeAxisNear");

                entity.Property(e => e.RightEyeVisualAcuityNear)
                    .HasColumnName("RightEyeVisualAcuityNear");

                entity.Property(e => e.LeftEyeVisualAcuityNear)
                    .HasColumnName("LeftEyeVisualAcuityNear");

                entity.Property(e => e.Diagnosis)
                    .HasColumnName("Diagnosis");

                entity.Property(e => e.Observations)
                    .HasColumnName("Observations");

                entity.Property(e => e.IdLensType)
                    .HasColumnName("IdLensType");

                entity.Property(e => e.CreatedBy)
                    .HasColumnName("CreatedBy");

                entity.Property(e => e.CreateDate)
                    .HasColumnName("CreateDate");

                entity.HasOne(p => p.Patients)
                    .WithMany()
                    .HasForeignKey(p => p.IdPatient)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.LensTypes)
                    .WithMany()
                    .HasForeignKey(p => p.IdLensType)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.Users)
                    .WithMany()
                    .HasForeignKey(p => p.CreatedBy)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<ProductImages>(entity =>
            {
                entity.HasKey(e => e.IdImage);

                entity.Property(e => e.IdImage)
                    .HasColumnName("IdImage")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.IdLensType)
                    .HasColumnName("IdLensType");

                entity.Property(e => e.IdGlassesType)
                    .HasColumnName("IdGlassesType");

                entity.Property(e => e.Image)
                    .HasColumnName("Image");

                entity.Property(e => e.ImageType)
                    .HasColumnName("ImageType");

                entity.Property(e => e.CreateDate)
                    .HasColumnName("CreateDate");

                entity.HasOne(p => p.LensTypes)
                    .WithMany()
                    .HasForeignKey(p => p.IdLensType)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.GlassesTypes)
                    .WithMany()
                    .HasForeignKey(p => p.IdGlassesType)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Profiles>(entity =>
            {
                entity.HasKey(e => e.IdProfile);

                entity.Property(e => e.IdProfile)
                    .HasColumnName("IdProfile")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.ProfileName)
                    .HasColumnName("ProfileName");

                entity.Property(e => e.Status)
                    .HasColumnName("Status");
            });

            modelBuilder.Entity<Relationships>(entity =>
            {
                entity.HasKey(e => e.IdRelationship);

                entity.Property(e => e.IdRelationship)
                    .HasColumnName("IdRelationship")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Name)
                    .HasColumnName("Name");

                entity.Property(e => e.Status)
                   .HasColumnName("Status");
            });

            modelBuilder.Entity<Users>(entity =>
            {
                entity.HasKey(e => e.IdUser);

                entity.Property(e => e.IdUser)
                    .HasColumnName("IdUser")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.IdDocumentType)
                    .HasColumnName("IdDocumentType")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.DocumentNumber)
                    .HasColumnName("DocumentNumber")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.FirstName)
                    .HasColumnName("FirstName")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.LastName)
                    .HasColumnName("LastName")
                    .ValueGeneratedOnAdd();

                entity.Property(e => e.Email)
                    .HasColumnName("Email");

                entity.Property(e => e.Password)
                    .HasColumnName("Password");

                entity.Property(e => e.Profile)
                    .HasColumnName("Profile");

                entity.Property(e => e.Status)
                    .HasColumnName("Status");

                entity.Property(e => e.CreateDate)
                    .HasColumnName("CreateDate");

                entity.Property(e => e.ModifyDate)
                    .HasColumnName("ModifyDate");

                entity.HasOne(p => p.Profiles)
                    .WithMany()
                    .HasForeignKey(p => p.Profile)
                    .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(p => p.DocumentTypes)
                    .WithMany()
                    .HasForeignKey(p => p.IdDocumentType)
                    .OnDelete(DeleteBehavior.Restrict);
            });
        }
    }
}
