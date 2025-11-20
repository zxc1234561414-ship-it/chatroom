using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace WebApplication1.Models;

public partial class AppdbContext : DbContext
{
    public AppdbContext()
    {
    }

    public AppdbContext(DbContextOptions<AppdbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<TAdminUser> TAdminUsers { get; set; }

    public virtual DbSet<TAffiliate> TAffiliates { get; set; }

    public virtual DbSet<TBuyPoint> TBuyPoints { get; set; }

    public virtual DbSet<TChatroom> TChatrooms { get; set; } = null!;

    public virtual DbSet<TMemberInfo> TMemberInfos { get; set; }

    public virtual DbSet<TMemberLevel> TMemberLevels { get; set; }

    public virtual DbSet<TMessage> TMessages { get; set; }

    public virtual DbSet<TPointPlan> TPointPlans { get; set; }

    public virtual DbSet<TProduct> TProducts { get; set; }

    public virtual DbSet<TSpeech> TSpeeches { get; set; }

    public virtual DbSet<TTopUp> TTopUps { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=localhost,1435;Initial Catalog=Appdb;User ID=sa;Password=Appdb@123456789;Trust Server Certificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TAdminUser>(entity =>
        {
            entity.HasKey(e => e.FId);

            entity.ToTable("tAdminUser");

            entity.Property(e => e.FId).HasColumnName("fId");
            entity.Property(e => e.FCreatedAt)
                .HasMaxLength(50)
                .HasColumnName("fCreatedAt");
            entity.Property(e => e.FEmail)
                .HasMaxLength(50)
                .HasColumnName("fEmail");
            entity.Property(e => e.FFailedLoginCount).HasColumnName("fFailedLoginCount");
            entity.Property(e => e.FIsDeleted).HasColumnName("fIsDeleted");
            entity.Property(e => e.FLastLoginAt)
                .HasMaxLength(50)
                .HasColumnName("fLastLoginAt");
            entity.Property(e => e.FPassword)
                .HasMaxLength(250)
                .HasColumnName("fPassword");
            entity.Property(e => e.FPhone)
                .HasMaxLength(50)
                .HasColumnName("fPhone");
            entity.Property(e => e.FRole).HasColumnName("fRole");
            entity.Property(e => e.FUsername)
                .HasMaxLength(50)
                .HasColumnName("fUsername");
        });

        modelBuilder.Entity<TAffiliate>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tAffiliate");

            entity.Property(e => e.FAffiliateCode)
                .HasMaxLength(50)
                .HasColumnName("fAffiliateCode");
            entity.Property(e => e.FClicks).HasColumnName("fClicks");
            entity.Property(e => e.FReferralUrl).HasColumnName("fReferralURL");
        });

        modelBuilder.Entity<TBuyPoint>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tBuyPoints");

            entity.Property(e => e.FBuyPointId).HasColumnName("fBuyPointId");
            entity.Property(e => e.FBuyPointPay)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("fBuyPointPay");
            entity.Property(e => e.FBuyPointResult)
                .HasMaxLength(50)
                .HasColumnName("fBuyPointResult");
            entity.Property(e => e.FBuyPointTime)
                .HasColumnType("datetime")
                .HasColumnName("fBuyPointTime");
            entity.Property(e => e.FBuyPointsCounts).HasColumnName("fBuyPointsCounts");
            entity.Property(e => e.FGrantedPoints).HasColumnName("fGrantedPoints");
            entity.Property(e => e.FMemberId).HasColumnName("fMemberId");
            entity.Property(e => e.FPaymentMethod)
                .HasMaxLength(50)
                .HasColumnName("fPaymentMethod");
            entity.Property(e => e.FPointPlanId).HasColumnName("fPointPlanId");
        });

        modelBuilder.Entity<TChatroom>(entity =>
        {
            entity.HasKey(e => e.FId);

            entity.ToTable("tChatroom");

            entity.Property(e => e.FId).HasColumnName("fId");
            entity.Property(e => e.FChatroomId).HasColumnName("fChatroomId");
            entity.Property(e => e.FChatroomName)
                .HasMaxLength(50)
                .HasColumnName("fChatroomName");
            entity.Property(e => e.FCreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("fCreatedAt");
            entity.Property(e => e.FUserId).HasColumnName("fUserId");
            entity.Property(e => e.FUserName)
                .HasMaxLength(50)
                .HasColumnName("fUserName");
        });

        modelBuilder.Entity<TMemberInfo>(entity =>
        {
            entity.HasKey(e => e.FMemberId).HasName("PK_tMemberInfos2");

            entity.ToTable("tMemberInfos");

            entity.Property(e => e.FMemberId).HasColumnName("fMemberId");
            entity.Property(e => e.FAffiliateCode)
                .HasMaxLength(200)
                .HasColumnName("fAffiliateCode");
            entity.Property(e => e.FBirthday).HasColumnName("fBirthday");
            entity.Property(e => e.FDelete).HasColumnName("fDelete");
            entity.Property(e => e.FDueDate)
                .HasColumnType("datetime")
                .HasColumnName("fDueDate");
            entity.Property(e => e.FEmail)
                .HasMaxLength(100)
                .HasColumnName("fEmail");
            entity.Property(e => e.FGender)
                .HasMaxLength(2)
                .HasColumnName("fGender");
            entity.Property(e => e.FMemberLevelId).HasColumnName("fMemberLevelId");
            entity.Property(e => e.FMemberName)
                .HasMaxLength(50)
                .HasColumnName("fMemberName");
            entity.Property(e => e.FPassword)
                .HasMaxLength(255)
                .HasColumnName("fPassword");
            entity.Property(e => e.FPhoneNumber)
                .HasMaxLength(10)
                .HasColumnName("fPhoneNumber");
            entity.Property(e => e.FPoints).HasColumnName("fPoints");
            entity.Property(e => e.FRegisterDate)
                .HasColumnType("datetime")
                .HasColumnName("fRegisterDate");
            entity.Property(e => e.FisBanned).HasColumnName("FIsBanned");
        });

        modelBuilder.Entity<TMemberLevel>(entity =>
        {
            entity
                .HasNoKey()
                .ToTable("tMemberLevels");

            entity.Property(e => e.FLevelName)
                .HasMaxLength(50)
                .HasColumnName("fLevelName");
            entity.Property(e => e.FMemberLevelId)
                .ValueGeneratedOnAdd()
                .HasColumnName("fMemberLevelId");
            entity.Property(e => e.FPointsShouldPayByMonth).HasColumnName("fPointsShouldPayByMonth");
        });

        modelBuilder.Entity<TMessage>(entity =>
        {
            entity.HasKey(e => e.FId);

            entity.ToTable("tMessage");

            entity.Property(e => e.FId).HasColumnName("fId");
            entity.Property(e => e.FChatroomId).HasColumnName("fChatroomId");
            entity.Property(e => e.FContent)
                .HasMaxLength(50)
                .HasColumnName("fContent");
            entity.Property(e => e.FDate)
                .HasMaxLength(50)
                .HasColumnName("fDate");
            entity.Property(e => e.FState).HasColumnName("fState");
            entity.Property(e => e.FUserId).HasColumnName("fUserId");
            entity.Property(e => e.FUserName)
                .HasMaxLength(50)
                .HasColumnName("fUserName");
        });

        modelBuilder.Entity<TPointPlan>(entity =>
        {
            entity.HasKey(e => e.FPointPlanId);

            entity.ToTable("tPointPlans");

            entity.Property(e => e.FPointPlanId).HasColumnName("fPointPlanId");
            entity.Property(e => e.FBonusPoints).HasColumnName("fBonusPoints");
            entity.Property(e => e.FCreatedAt)
                .HasColumnType("datetime")
                .HasColumnName("fCreatedAt");
            entity.Property(e => e.FIsActive).HasColumnName("fIsActive");
            entity.Property(e => e.FPlanName)
                .HasMaxLength(50)
                .HasColumnName("fPlanName");
            entity.Property(e => e.FPointsGranted).HasColumnName("fPointsGranted");
            entity.Property(e => e.FPriceNtd)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("fPriceNTD");
            entity.Property(e => e.FUpdatedAt)
                .HasColumnType("datetime")
                .HasColumnName("fUpdatedAt");
        });

        modelBuilder.Entity<TProduct>(entity =>
        {
            entity.HasKey(e => e.FProductId);

            entity.ToTable("tProduct");

            entity.Property(e => e.FProductId).HasColumnName("fProductID");
            entity.Property(e => e.FDescription)
                .HasMaxLength(150)
                .HasColumnName("fDescription");
            entity.Property(e => e.FImagesUrl)
                .HasMaxLength(50)
                .HasColumnName("fImagesURL");
            entity.Property(e => e.FIsActive)
                .HasMaxLength(50)
                .HasColumnName("fIsActive");
            entity.Property(e => e.FName)
                .HasMaxLength(50)
                .HasColumnName("fName");
            entity.Property(e => e.FPrice).HasColumnName("fPrice");
            entity.Property(e => e.FProductCode)
                .HasMaxLength(50)
                .HasColumnName("fProductCode");
            entity.Property(e => e.FProductType)
                .HasMaxLength(50)
                .HasColumnName("fProductType");
            entity.Property(e => e.FReleaseAt)
                .HasColumnType("datetime")
                .HasColumnName("fReleaseAt");
            entity.Property(e => e.FRetireAt)
                .HasColumnType("datetime")
                .HasColumnName("fRetireAt");
        });

        modelBuilder.Entity<TSpeech>(entity =>
        {
            entity.HasKey(e => e.FId);

            entity.ToTable("tSpeech");

            entity.Property(e => e.FId).HasColumnName("fId");
            entity.Property(e => e.FAlterDate)
                .HasColumnType("datetime")
                .HasColumnName("fAlterDate");
            entity.Property(e => e.FChatroomId).HasColumnName("fChatroomId");
            entity.Property(e => e.FDate)
                .HasMaxLength(50)
                .HasColumnName("fDate");
            entity.Property(e => e.FSpeech)
                .HasMaxLength(50)
                .HasColumnName("fSpeech");
            entity.Property(e => e.FState).HasColumnName("fState");
            entity.Property(e => e.FUserId).HasColumnName("fUserID");
            entity.Property(e => e.FUserName)
                .HasMaxLength(50)
                .HasColumnName("fUserName");
        });

        modelBuilder.Entity<TTopUp>(entity =>
        {
            entity.HasKey(e => e.FTopUpId);

            entity.ToTable("tTopUp");

            entity.Property(e => e.FTopUpId).HasColumnName("fTopUpId");
            entity.Property(e => e.FMemberId).HasColumnName("fMemberId");
            entity.Property(e => e.FProductId).HasColumnName("fProductID");
            entity.Property(e => e.FTopUpCounts).HasColumnName("fTopUpCounts");
            entity.Property(e => e.FTopUpPoints).HasColumnName("fTopUpPoints");
            entity.Property(e => e.FTopUpResult)
                .HasMaxLength(50)
                .HasColumnName("fTopUpResult");
            entity.Property(e => e.FTopUpTime)
                .HasColumnType("datetime")
                .HasColumnName("fTopUpTime");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
