using EduHub.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace EduHub.Infrastructure.Persistence;

public class EduHubDbContext(DbContextOptions<EduHubDbContext> options) : DbContext(options)
{
    public DbSet<Member> Members => Set<Member>();
    public DbSet<Club> Clubs => Set<Club>();
    public DbSet<Event> Events => Set<Event>();
    public DbSet<Registration> Registrations => Set<Registration>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Member>(b =>
        {
            b.ToTable("members");
            b.HasKey(m => m.Id);
            b.Property(m => m.StudentId).HasMaxLength(20).IsRequired();
            b.HasIndex(m => m.StudentId).IsUnique();
            b.Property(m => m.FullName).HasMaxLength(150).IsRequired();
            b.Property(m => m.Email).HasMaxLength(200).IsRequired();
            b.HasIndex(m => m.Email).IsUnique();
        });

        modelBuilder.Entity<Club>(b =>
        {
            b.ToTable("clubs");
            b.HasKey(c => c.Id);
            b.Property(c => c.Name).HasMaxLength(150).IsRequired();
            b.Property(c => c.Description).HasMaxLength(1000);
        });

        modelBuilder.Entity<Event>(b =>
        {
            b.ToTable("events");
            b.HasKey(e => e.Id);
            b.Property(e => e.Name).HasMaxLength(200).IsRequired();
            b.Property(e => e.Description).HasMaxLength(2000);
            b.Property(e => e.Location).HasMaxLength(200);
            b.Property(e => e.Capacity).HasDefaultValue(100);
            b.HasOne<Club>()
                .WithMany()
                .HasForeignKey(e => e.ClubId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<Registration>(b =>
        {
            b.ToTable("registrations");
            b.HasKey(r => r.Id);
            b.Property(r => r.Status).HasMaxLength(20).IsRequired();
            b.HasOne<Member>()
                .WithMany()
                .HasForeignKey(r => r.MemberId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasOne<Event>()
                .WithMany()
                .HasForeignKey(r => r.EventId)
                .OnDelete(DeleteBehavior.Cascade);
            b.HasIndex(r => new { r.MemberId, r.EventId }).IsUnique();
        });
    }

    public async Task SeedAsync(CancellationToken ct = default)
    {
        if (await Clubs.AnyAsync(ct))
            return;

        var techClub = Club.Create("Tech Club", "Câu lạc bộ công nghệ và lập trình");
        var musicClub = Club.Create("Music Club", "Câu lạc bộ âm nhạc sinh viên");
        var volunteerClub = Club.Create("Volunteer Club", "Câu lạc bộ tình nguyện cộng đồng");

        Clubs.AddRange(techClub, musicClub, volunteerClub);

        var workshopEvent = Event.Create(
            "Workshop EF Core & PostgreSQL",
            techClub.Id,
            DateTime.UtcNow.AddDays(7),
            capacity: 2,
            description: "Thực hành EF Core, Dapper và Clean Architecture (sức chứa 2 để demo đầy).",
            location: "Phòng B201");

        var acousticEvent = Event.Create(
            "Acoustic Night",
            musicClub.Id,
            DateTime.UtcNow.AddDays(14),
            capacity: 50,
            description: "Đêm nhạc acoustic cuối tuần.",
            location: "Hội trường A");

        Events.AddRange(workshopEvent, acousticEvent);

        var sv001 = Member.Create("SV001", "Nguyễn Văn An", "an.sv001@student.dthu.edu.vn");
        var sv002 = Member.Create("SV002", "Trần Thị Bình", "binh.sv002@student.dthu.edu.vn");
        var sv003 = Member.Create("SV003", "Lê Hoàng Cường", "cuong.sv003@student.dthu.edu.vn");

        Members.AddRange(sv001, sv002, sv003);

        await SaveChangesAsync(ct);
    }
}
