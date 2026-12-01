using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace ZH3_Gtvmk5.Forms.JokeModels;

public partial class FunnyDatabaseContext : DbContext
{
    public FunnyDatabaseContext()
    {
    }

    public FunnyDatabaseContext(DbContextOptions<FunnyDatabaseContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Band> Bands { get; set; }

    public virtual DbSet<Book> Books { get; set; }

    public virtual DbSet<Bookmark> Bookmarks { get; set; }

    public virtual DbSet<ColorAndMeaning> ColorAndMeanings { get; set; }

    public virtual DbSet<Film> Films { get; set; }

    public virtual DbSet<HauntedPlace> HauntedPlaces { get; set; }

    public virtual DbSet<HistoricalLeader> HistoricalLeaders { get; set; }

    public virtual DbSet<Joke> Jokes { get; set; }

    public virtual DbSet<MythicalCreature> MythicalCreatures { get; set; }

    public virtual DbSet<ShortQuote> ShortQuotes { get; set; }

    public virtual DbSet<UrbanMyth> UrbanMyths { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Data Source=bit.uni-corvinus.hu;Initial Catalog=FunnyDatabase;User ID=vendeg;Password=12345;Encrypt=False");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Band>(entity =>
        {
            entity.HasKey(e => e.BandId).HasName("PK__Bands__A036938890C52388");

            entity.ToTable("Band");

            entity.Property(e => e.BandId).HasColumnName("BandID");
            entity.Property(e => e.Country)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Genre)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Book>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__Books__3214EC079C8AE7FE");

            entity.ToTable("Book");

            entity.Property(e => e.Author).HasMaxLength(255);
            entity.Property(e => e.Genre).HasMaxLength(100);
            entity.Property(e => e.Title).HasMaxLength(255);
        });

        modelBuilder.Entity<Bookmark>(entity =>
        {
            entity.HasKey(e => e.BookmarkId).HasName("PK__Bookmark__541A3A91EDB47184");

            entity.ToTable("Bookmark");

            entity.Property(e => e.BookmarkId).HasColumnName("BookmarkID");
            entity.Property(e => e.Category).HasMaxLength(100);
            entity.Property(e => e.CreatedAt).HasColumnType("datetime");
            entity.Property(e => e.Title).HasMaxLength(200);
            entity.Property(e => e.Url)
                .HasMaxLength(500)
                .HasColumnName("URL");
        });

        modelBuilder.Entity<ColorAndMeaning>(entity =>
        {
            entity.HasKey(e => e.ColorId).HasName("PK__ColorsAn__8DA7676D6CD8439B");

            entity.ToTable("ColorAndMeaning");

            entity.Property(e => e.ColorId).HasColumnName("ColorID");
            entity.Property(e => e.Color)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Culture)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Meaning)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Film>(entity =>
        {
            entity.HasKey(e => e.FilmId).HasName("PK__Films__6D1D229CCCD36193");

            entity.ToTable("Film");

            entity.Property(e => e.FilmId).HasColumnName("FilmID");
            entity.Property(e => e.Genre)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Title)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<HauntedPlace>(entity =>
        {
            entity.HasKey(e => e.PlaceId).HasName("PK__HauntedP__D5222B4EF7CCB38F");

            entity.ToTable("HauntedPlace");

            entity.Property(e => e.PlaceId).HasColumnName("PlaceID");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Location)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(150)
                .IsUnicode(false);
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<HistoricalLeader>(entity =>
        {
            entity.HasKey(e => e.LeaderId).HasName("PK__Historic__FCCA65F617A96891");

            entity.ToTable("HistoricalLeader");

            entity.Property(e => e.LeaderId).HasColumnName("LeaderID");
            entity.Property(e => e.Country)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Joke>(entity =>
        {
            entity.HasKey(e => e.JokeSk);

            entity.ToTable("Joke");

            entity.Property(e => e.JokeSk).HasColumnName("JokeSK");
        });

        modelBuilder.Entity<MythicalCreature>(entity =>
        {
            entity.HasKey(e => e.CreatureId).HasName("PK__Mythical__ED0E7D524E52AA86");

            entity.ToTable("MythicalCreature");

            entity.Property(e => e.CreatureId).HasColumnName("CreatureID");
            entity.Property(e => e.Description)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Origin)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<ShortQuote>(entity =>
        {
            entity.HasKey(e => e.QuoteId).HasName("PK__ShortQuo__AF9688E15B209E53");

            entity.ToTable("ShortQuote");

            entity.Property(e => e.QuoteId).HasColumnName("QuoteID");
            entity.Property(e => e.Author)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Category)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Quote)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<UrbanMyth>(entity =>
        {
            entity.HasKey(e => e.MythId).HasName("PK__UrbanMyt__0955917D440DE31D");

            entity.ToTable("UrbanMyth");

            entity.Property(e => e.MythId).HasColumnName("MythID");
            entity.Property(e => e.MythDescription).HasMaxLength(255);
            entity.Property(e => e.MythTitle).HasMaxLength(100);
            entity.Property(e => e.Source).HasMaxLength(100);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
