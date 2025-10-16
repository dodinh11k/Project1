using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using WebApplication2.Models;

namespace WebApplication2.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Contact> Contacts { get; set; }

    public virtual DbSet<Conversation> Conversations { get; set; }

    public virtual DbSet<Conversationmember> Conversationmembers { get; set; }

    public virtual DbSet<Guide> Guides { get; set; }

    public virtual DbSet<Message> Messages { get; set; }

    public virtual DbSet<Plant> Plants { get; set; }

    public virtual DbSet<Plantcategory> Plantcategories { get; set; }

    public virtual DbSet<Plantdetail> Plantdetails { get; set; }

    public virtual DbSet<Plantreview> Plantreviews { get; set; }

    public virtual DbSet<Region> Regions { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Reviewlike> Reviewlikes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Database=FindTreeV6;Username=postgres;Password=123");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Contact>(entity =>
        {
            entity.HasKey(e => e.Contactid).HasName("contacts_pkey");

            entity.ToTable("contacts");

            entity.Property(e => e.Contactid).HasColumnName("contactid");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.Message).HasColumnName("message");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.Submittedat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("submittedat");
        });

        modelBuilder.Entity<Conversation>(entity =>
        {
            entity.HasKey(e => e.Conversationid).HasName("conversations_pkey");

            entity.ToTable("conversations");

            entity.Property(e => e.Conversationid).HasColumnName("conversationid");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("createdat");
        });

        modelBuilder.Entity<Conversationmember>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("conversationmembers_pkey");

            entity.ToTable("conversationmembers");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Conversationid).HasColumnName("conversationid");
            entity.Property(e => e.Userid).HasColumnName("userid");

            entity.HasOne(d => d.Conversation).WithMany(p => p.Conversationmembers)
                .HasForeignKey(d => d.Conversationid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("conversationmembers_conversationid_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.Conversationmembers)
                .HasForeignKey(d => d.Userid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("conversationmembers_userid_fkey");
        });

        modelBuilder.Entity<Guide>(entity =>
        {
            entity.HasKey(e => e.Guideid).HasName("guides_pkey");

            entity.ToTable("guides");

            entity.Property(e => e.Guideid).HasColumnName("guideid");
            entity.Property(e => e.Authorid).HasColumnName("authorid");
            entity.Property(e => e.Content).HasColumnName("content");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("createdat");
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .HasColumnName("title");

            entity.HasOne(d => d.Author).WithMany(p => p.Guides)
                .HasForeignKey(d => d.Authorid)
                .HasConstraintName("guides_authorid_fkey");
        });

        modelBuilder.Entity<Message>(entity =>
        {
            entity.HasKey(e => e.Messageid).HasName("messages_pkey");

            entity.ToTable("messages");

            entity.Property(e => e.Messageid).HasColumnName("messageid");
            entity.Property(e => e.Content).HasColumnName("content");
            entity.Property(e => e.Conversationid).HasColumnName("conversationid");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("createdat");
            entity.Property(e => e.Isread)
                .HasDefaultValue(false)
                .HasColumnName("isread");
            entity.Property(e => e.Receiverid).HasColumnName("receiverid");
            entity.Property(e => e.Senderid).HasColumnName("senderid");

            entity.HasOne(d => d.Conversation).WithMany(p => p.Messages)
                .HasForeignKey(d => d.Conversationid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("messages_conversationid_fkey");

            entity.HasOne(d => d.Receiver).WithMany(p => p.MessageReceivers)
                .HasForeignKey(d => d.Receiverid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("messages_receiverid_fkey");

            entity.HasOne(d => d.Sender).WithMany(p => p.MessageSenders)
                .HasForeignKey(d => d.Senderid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("messages_senderid_fkey");
        });

        modelBuilder.Entity<Plant>(entity =>
        {
            entity.HasKey(e => e.Plantid).HasName("plants_pkey");

            entity.ToTable("plants");

            entity.Property(e => e.Plantid).HasColumnName("plantid");
            entity.Property(e => e.Avgrating)
                .HasPrecision(3, 2)
                .HasDefaultValueSql("0")
                .HasColumnName("avgrating");
            entity.Property(e => e.Categoryid).HasColumnName("categoryid");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("createdat");
            entity.Property(e => e.Imageurl).HasColumnName("imageurl");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .HasColumnName("name");
            entity.Property(e => e.Origin)
                .HasMaxLength(150)
                .HasColumnName("origin");
            entity.Property(e => e.Ratingcount)
                .HasDefaultValue(0)
                .HasColumnName("ratingcount");
            entity.Property(e => e.Regionid).HasColumnName("regionid");
            entity.Property(e => e.Scientificname)
                .HasMaxLength(150)
                .HasColumnName("scientificname");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValueSql("'Common'::character varying")
                .HasColumnName("status");

            entity.HasOne(d => d.Category).WithMany(p => p.Plants)
                .HasForeignKey(d => d.Categoryid)
                .HasConstraintName("plants_categoryid_fkey");

            entity.HasOne(d => d.Region).WithMany(p => p.Plants)
                .HasForeignKey(d => d.Regionid)
                .HasConstraintName("plants_regionid_fkey");
        });

        modelBuilder.Entity<Plantcategory>(entity =>
        {
            entity.HasKey(e => e.Categoryid).HasName("plantcategory_pkey");

            entity.ToTable("plantcategory");

            entity.Property(e => e.Categoryid).HasColumnName("categoryid");
            entity.Property(e => e.Categoryname)
                .HasMaxLength(100)
                .HasColumnName("categoryname");
            entity.Property(e => e.Description).HasColumnName("description");
        });

        modelBuilder.Entity<Plantdetail>(entity =>
        {
            entity.HasKey(e => e.Detailid).HasName("plantdetail_pkey");

            entity.ToTable("plantdetail");

            entity.Property(e => e.Detailid).HasColumnName("detailid");
            entity.Property(e => e.Caretips).HasColumnName("caretips");
            entity.Property(e => e.Climaterequirements).HasColumnName("climaterequirements");
            entity.Property(e => e.Commondiseases).HasColumnName("commondiseases");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("createdat");
            entity.Property(e => e.Detailtext).HasColumnName("detailtext");
            entity.Property(e => e.Fertilizationguidelines).HasColumnName("fertilizationguidelines");
            entity.Property(e => e.Growthduration)
                .HasMaxLength(100)
                .HasColumnName("growthduration");
            entity.Property(e => e.Harvestseason)
                .HasMaxLength(100)
                .HasColumnName("harvestseason");
            entity.Property(e => e.Identificationsigns).HasColumnName("identificationsigns");
            entity.Property(e => e.Imageurl)
                .HasMaxLength(255)
                .HasColumnName("imageurl");
            entity.Property(e => e.Plantid).HasColumnName("plantid");
            entity.Property(e => e.Soilrequirements).HasColumnName("soilrequirements");
            entity.Property(e => e.Suitableclimate)
                .HasMaxLength(150)
                .HasColumnName("suitableclimate");
            entity.Property(e => e.Title)
                .HasMaxLength(200)
                .HasColumnName("title");
            entity.Property(e => e.Usage).HasColumnName("usage");
            entity.Property(e => e.Wateringneeds)
                .HasMaxLength(100)
                .HasColumnName("wateringneeds");

            entity.HasOne(d => d.Plant).WithMany(p => p.Plantdetails)
                .HasForeignKey(d => d.Plantid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("plantdetail_plantid_fkey");
        });

        modelBuilder.Entity<Plantreview>(entity =>
        {
            entity.HasKey(e => e.Reviewid).HasName("plantreviews_pkey");

            entity.ToTable("plantreviews");

            entity.Property(e => e.Reviewid).HasColumnName("reviewid");
            entity.Property(e => e.Comment).HasColumnName("comment");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("now()")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("createdat");
            entity.Property(e => e.Plantid).HasColumnName("plantid");
            entity.Property(e => e.Rating).HasColumnName("rating");
            entity.Property(e => e.Userid).HasColumnName("userid");

            entity.HasOne(d => d.Plant).WithMany(p => p.Plantreviews)
                .HasForeignKey(d => d.Plantid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("plantreviews_plantid_fkey");

            entity.HasOne(d => d.User).WithMany(p => p.Plantreviews)
                .HasForeignKey(d => d.Userid)
                .OnDelete(DeleteBehavior.Cascade)
                .HasConstraintName("plantreviews_userid_fkey");
        });

        modelBuilder.Entity<Reviewlike>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("reviewlikes_pkey");

            entity.ToTable("reviewlike");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Reviewid).HasColumnName("reviewid");
            entity.Property(e => e.Userid).HasColumnName("userid");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("createdat");
        });

        modelBuilder.Entity<Region>(entity =>
        {
            entity.HasKey(e => e.Regionid).HasName("regions_pkey");

            entity.ToTable("regions");

            entity.Property(e => e.Regionid).HasColumnName("regionid");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.Regionname)
                .HasMaxLength(100)
                .HasColumnName("regionname");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Userid).HasName("users_pkey");

            entity.ToTable("users");

            entity.HasIndex(e => e.Username, "users_username_key").IsUnique();

            entity.Property(e => e.Userid).HasColumnName("userid");
            entity.Property(e => e.Avatar)
                .HasMaxLength(255)
                .HasColumnName("avatar");
            entity.Property(e => e.Createdat)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("createdat");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .HasColumnName("email");
            entity.Property(e => e.Fullname)
                .HasMaxLength(100)
                .HasColumnName("fullname");
            entity.Property(e => e.Password).HasColumnName("password");
            entity.Property(e => e.Role)
                .HasMaxLength(20)
                .HasColumnName("role");
            entity.Property(e => e.Username)
                .HasMaxLength(50)
                .HasColumnName("username");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
