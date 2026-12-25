using backend.Models;
using Microsoft.EntityFrameworkCore;

namespace backend.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Equipment> Equipment => Set<Equipment>();
    public DbSet<Ticket> Tickets => Set<Ticket>();
    public DbSet<UserRole> UserRoles => Set<UserRole>();
    public DbSet<TicketStatus> TicketStatuses => Set<TicketStatus>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserRole>(e =>
        {
            e.ToTable("user_roles");
            e.HasKey(x => x.Code).HasName("user_roles_pkey");
            e.Property(x => x.Code).HasColumnName("code").HasMaxLength(30);
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(80).IsRequired();
        });

        modelBuilder.Entity<TicketStatus>(e =>
        {
            e.ToTable("ticket_statuses");
            e.HasKey(x => x.Code).HasName("ticket_statuses_pkey");
            e.Property(x => x.Code).HasColumnName("code").HasMaxLength(30);
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(80).IsRequired();
        });

        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("users");
            e.HasKey(x => x.Id).HasName("users_pkey");
            e.Property(x => x.Id).HasColumnName("id").UseIdentityByDefaultColumn();
            e.Property(x => x.FullName).HasColumnName("full_name").HasMaxLength(150).IsRequired();
            e.Property(x => x.Email).HasColumnName("email").HasMaxLength(254).IsRequired();
            e.Property(x => x.Login).HasColumnName("login").HasMaxLength(80).IsRequired();
            e.Property(x => x.Role).HasColumnName("role").HasMaxLength(30).HasDefaultValue("Исполнитель").IsRequired();
            e.Property(x => x.PasswordHash).HasColumnName("password_hash").IsRequired();
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("CURRENT_TIMESTAMP");
            e.HasIndex(x => x.Email).IsUnique().HasDatabaseName("users_email_key");
            e.HasIndex(x => x.Login).IsUnique().HasDatabaseName("users_login_key");
            e.HasOne(x => x.RoleLookup).WithMany(x => x.Users).HasForeignKey(x => x.Role)
                .HasPrincipalKey(x => x.Code).OnDelete(DeleteBehavior.Restrict).HasConstraintName("users_role_fkey");
        });

        modelBuilder.Entity<Equipment>(e =>
        {
            e.ToTable("equipment");
            e.HasKey(x => x.Id).HasName("equipment_pkey");
            e.Property(x => x.Id).HasColumnName("id").UseIdentityByDefaultColumn();
            e.Property(x => x.Name).HasColumnName("name").HasMaxLength(150).IsRequired();
            e.Property(x => x.InventoryNumber).HasColumnName("inventory_number").HasMaxLength(50);
            e.Property(x => x.Location).HasColumnName("location").HasMaxLength(150);
            e.HasIndex(x => x.Name).IsUnique().HasDatabaseName("equipment_name_key");
            e.HasIndex(x => x.InventoryNumber).IsUnique().HasDatabaseName("equipment_inventory_number_key");
        });

        modelBuilder.Entity<Ticket>(e =>
        {
            e.ToTable("tickets", t =>
            {
                t.HasCheckConstraint("tickets_title_check", "char_length(trim(title)) BETWEEN 5 AND 80");
                t.HasCheckConstraint("tickets_description_check", "char_length(trim(description)) BETWEEN 10 AND 500");
            });
            e.HasKey(x => x.Id).HasName("tickets_pkey");
            e.Property(x => x.Id).HasColumnName("id").UseIdentityByDefaultColumn();
            e.Property(x => x.Number).HasColumnName("number").HasMaxLength(30).IsRequired();
            e.Property(x => x.Title).HasColumnName("title").HasMaxLength(80).IsRequired();
            e.Property(x => x.Description).HasColumnName("description").HasMaxLength(500).IsRequired();
            e.Property(x => x.EquipmentId).HasColumnName("equipment_id");
            e.Property(x => x.Status).HasColumnName("status").HasMaxLength(30).HasDefaultValue("New").IsRequired();
            e.Property(x => x.CreatedAt).HasColumnName("created_at").HasColumnType("timestamp with time zone").HasDefaultValueSql("CURRENT_TIMESTAMP");
            e.Property(x => x.CreatedByUserId).HasColumnName("created_by_user_id");
            e.Property(x => x.AssigneeUserId).HasColumnName("assignee_user_id");
            e.HasIndex(x => x.Number).IsUnique().HasDatabaseName("tickets_number_key");
            e.HasIndex(x => x.Status).HasDatabaseName("tickets_status_idx");
            e.HasIndex(x => x.EquipmentId).HasDatabaseName("tickets_equipment_id_idx");
            e.HasIndex(x => x.CreatedAt).IsDescending().HasDatabaseName("tickets_created_at_idx");
            e.HasIndex(x => x.AssigneeUserId).HasDatabaseName("tickets_assignee_user_id_idx");
            e.HasOne(x => x.StatusLookup).WithMany(x => x.Tickets).HasForeignKey(x => x.Status)
                .HasPrincipalKey(x => x.Code).OnDelete(DeleteBehavior.Restrict).HasConstraintName("tickets_status_fkey");
            e.HasOne(x => x.Equipment).WithMany(x => x.Tickets).HasForeignKey(x => x.EquipmentId)
                .OnDelete(DeleteBehavior.Restrict).HasConstraintName("tickets_equipment_id_fkey");
            e.HasOne(x => x.CreatedByUser).WithMany(x => x.CreatedTickets).HasForeignKey(x => x.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict).HasConstraintName("tickets_created_by_user_id_fkey");
            e.HasOne(x => x.AssigneeUser).WithMany(x => x.AssignedTickets).HasForeignKey(x => x.AssigneeUserId)
                .OnDelete(DeleteBehavior.SetNull).HasConstraintName("tickets_assignee_user_id_fkey");
        });
    }
}
