using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace KiqoffAppAPIs.Models;

public partial class KiqOffDbContext : DbContext
{
    public KiqOffDbContext()
    {
    }

    public KiqOffDbContext(DbContextOptions<KiqOffDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<AuthUser> AuthUsers { get; set; }

    public virtual DbSet<Competition> Competitions { get; set; }

    public virtual DbSet<Match> Matches { get; set; }

    public virtual DbSet<MatchAppearance> MatchAppearances { get; set; }

    public virtual DbSet<MatchAvailability> MatchAvailabilities { get; set; }

    public virtual DbSet<MatchEvent> MatchEvents { get; set; }

    public virtual DbSet<MatchEventType> MatchEventTypes { get; set; }

    public virtual DbSet<MatchResultCache> MatchResultCaches { get; set; }

    public virtual DbSet<PlayerStat> PlayerStats { get; set; }

    public virtual DbSet<Position> Positions { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<Season> Seasons { get; set; }

    public virtual DbSet<Team> Teams { get; set; }

    public virtual DbSet<TeamMembership> TeamMemberships { get; set; }

    public virtual DbSet<TeamRole> TeamRoles { get; set; }

    public virtual DbSet<TeamStat> TeamStats { get; set; }

    public virtual DbSet<User> Users { get; set; }

    public virtual DbSet<Venue> Venues { get; set; }

 // REMOVE THESE COMMENT OUT SLASHES TO ALLOW LOCAL DB ACCESS FOR DEV   protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
//#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
//        => optionsBuilder.UseSqlServer("Server=localhost;Database=KiqOffDB;Trusted_Connection=True;Encrypt=False;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<AuthUser>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__auth_use__B9BE370F025B164D");

            entity.ToTable("auth_users");

            entity.Property(e => e.UserId)
                .ValueGeneratedNever()
                .HasColumnName("user_id");
            entity.Property(e => e.LastLoginAt)
                .HasColumnType("datetime")
                .HasColumnName("last_login_at");
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .HasColumnName("password_hash");

            entity.HasOne(d => d.User).WithOne(p => p.AuthUser)
                .HasForeignKey<AuthUser>(d => d.UserId)
                .HasConstraintName("FK_auth_users_users");
        });

        modelBuilder.Entity<Competition>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__competit__3213E83F09FB31B0");

            entity.ToTable("competitions");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.Type)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("type");
        });

        modelBuilder.Entity<Match>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__matches__3213E83F1AFCAF67");

            entity.ToTable("matches");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CompetitionId).HasColumnName("competition_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.KickoffAt)
                .HasColumnType("datetime")
                .HasColumnName("kickoff_at");
            entity.Property(e => e.MeetAt)
                .HasColumnType("datetime")
                .HasColumnName("meet_at");
            entity.Property(e => e.OpponentName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("opponent_name");
            entity.Property(e => e.SeasonId).HasColumnName("season_id");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("scheduled")
                .HasColumnName("status");
            entity.Property(e => e.TeamId).HasColumnName("team_id");
            entity.Property(e => e.UpdatedAt)
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
            entity.Property(e => e.UpdatedBy).HasColumnName("updated_by");
            entity.Property(e => e.VenueId).HasColumnName("venue_id");

            entity.HasOne(d => d.Competition).WithMany(p => p.Matches)
                .HasForeignKey(d => d.CompetitionId)
                .HasConstraintName("FK_matches_competition");

            entity.HasOne(d => d.CreatedByNavigation).WithMany(p => p.MatchCreatedByNavigations)
                .HasForeignKey(d => d.CreatedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_matches_created_by");

            entity.HasOne(d => d.Season).WithMany(p => p.Matches)
                .HasForeignKey(d => d.SeasonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_matches_season");

            entity.HasOne(d => d.Team).WithMany(p => p.Matches)
                .HasForeignKey(d => d.TeamId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_matches_team");

            entity.HasOne(d => d.UpdatedByNavigation).WithMany(p => p.MatchUpdatedByNavigations)
                .HasForeignKey(d => d.UpdatedBy)
                .HasConstraintName("FK_matches_updated_by");

            entity.HasOne(d => d.Venue).WithMany(p => p.Matches)
                .HasForeignKey(d => d.VenueId)
                .HasConstraintName("FK_matches_venue");
        });

        modelBuilder.Entity<MatchAppearance>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__match_ap__3213E83F83379616");

            entity.ToTable("match_appearances");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.MatchId).HasColumnName("match_id");
            entity.Property(e => e.PositionId).HasColumnName("position_id");
            entity.Property(e => e.Started).HasColumnName("started");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Match).WithMany(p => p.MatchAppearances)
                .HasForeignKey(d => d.MatchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_match_appearances_match");

            entity.HasOne(d => d.Position).WithMany(p => p.MatchAppearances)
                .HasForeignKey(d => d.PositionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_match_appearances_position");

            entity.HasOne(d => d.User).WithMany(p => p.MatchAppearances)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_match_appearances_user");
        });

        modelBuilder.Entity<MatchAvailability>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__match_av__3213E83F24A9109B");

            entity.ToTable("match_availability");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.MatchId).HasColumnName("match_id");
            entity.Property(e => e.RespondedAt)
                .HasColumnType("datetime")
                .HasColumnName("responded_at");
            entity.Property(e => e.RsvpStatus)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("unknown")
                .HasColumnName("rsvp_status");
            entity.Property(e => e.SelectedAt)
                .HasColumnType("datetime")
                .HasColumnName("selected_at");
            entity.Property(e => e.SelectedBy).HasColumnName("selected_by");
            entity.Property(e => e.SelectionStatus)
                .HasMaxLength(20)
                .IsUnicode(false)
                .HasDefaultValue("pending")
                .HasColumnName("selection_status");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.Match).WithMany(p => p.MatchAvailabilities)
                .HasForeignKey(d => d.MatchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_match_availability_match");

            entity.HasOne(d => d.SelectedByNavigation).WithMany(p => p.MatchAvailabilitySelectedByNavigations)
                .HasForeignKey(d => d.SelectedBy)
                .HasConstraintName("FK_match_availability_selected_by");

            entity.HasOne(d => d.User).WithMany(p => p.MatchAvailabilityUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_match_availability_user");
        });

        modelBuilder.Entity<MatchEvent>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__match_ev__3213E83F9D721EF1");

            entity.ToTable("match_events");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.MatchId).HasColumnName("match_id");
            entity.Property(e => e.PlayerId).HasColumnName("player_id");
            entity.Property(e => e.RelatedPlayerId).HasColumnName("related_player_id");
            entity.Property(e => e.TeamId).HasColumnName("team_id");
            entity.Property(e => e.TypeId).HasColumnName("type_id");

            entity.HasOne(d => d.Match).WithMany(p => p.MatchEvents)
                .HasForeignKey(d => d.MatchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_match_events_match");

            entity.HasOne(d => d.Player).WithMany(p => p.MatchEventPlayers)
                .HasForeignKey(d => d.PlayerId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_match_events_player");

            entity.HasOne(d => d.RelatedPlayer).WithMany(p => p.MatchEventRelatedPlayers)
                .HasForeignKey(d => d.RelatedPlayerId)
                .HasConstraintName("FK_match_events_related_player");

            entity.HasOne(d => d.Team).WithMany(p => p.MatchEvents)
                .HasForeignKey(d => d.TeamId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_match_events_team");

            entity.HasOne(d => d.Type).WithMany(p => p.MatchEvents)
                .HasForeignKey(d => d.TypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_match_events_type");
        });

        modelBuilder.Entity<MatchEventType>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__match_ev__3213E83FCDA35954");

            entity.ToTable("match_event_types");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("name");
        });

        modelBuilder.Entity<MatchResultCache>(entity =>
        {
            entity.HasKey(e => e.MatchId).HasName("PK__match_re__9D7FCBA351338A01");

            entity.ToTable("match_result_cache");

            entity.Property(e => e.MatchId)
                .ValueGeneratedNever()
                .HasColumnName("match_id");
            entity.Property(e => e.AwayGoals).HasColumnName("away_goals");
            entity.Property(e => e.HomeGoals).HasColumnName("home_goals");
            entity.Property(e => e.Result)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("result");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("updated_at");

            entity.HasOne(d => d.Match).WithOne(p => p.MatchResultCache)
                .HasForeignKey<MatchResultCache>(d => d.MatchId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_match_result_cache_match");
        });

        modelBuilder.Entity<PlayerStat>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__player_s__3213E83FC152BC27");

            entity.ToTable("player_stats");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Appearances).HasColumnName("appearances");
            entity.Property(e => e.Assists).HasColumnName("assists");
            entity.Property(e => e.CleanSheets).HasColumnName("clean_sheets");
            entity.Property(e => e.CompetitionId).HasColumnName("competition_id");
            entity.Property(e => e.Goals).HasColumnName("goals");
            entity.Property(e => e.LastCalculatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("last_calculated_at");
            entity.Property(e => e.RedCards).HasColumnName("red_cards");
            entity.Property(e => e.SeasonId).HasColumnName("season_id");
            entity.Property(e => e.Starts).HasColumnName("starts");
            entity.Property(e => e.TeamId).HasColumnName("team_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");
            entity.Property(e => e.YellowCards).HasColumnName("yellow_cards");

            entity.HasOne(d => d.Competition).WithMany(p => p.PlayerStats)
                .HasForeignKey(d => d.CompetitionId)
                .HasConstraintName("FK_player_stats_competition");

            entity.HasOne(d => d.Season).WithMany(p => p.PlayerStats)
                .HasForeignKey(d => d.SeasonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_player_stats_season");

            entity.HasOne(d => d.Team).WithMany(p => p.PlayerStats)
                .HasForeignKey(d => d.TeamId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_player_stats_team");

            entity.HasOne(d => d.User).WithMany(p => p.PlayerStats)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_player_stats_user");
        });

        modelBuilder.Entity<Position>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__position__3213E83FA351B86F");

            entity.ToTable("positions");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(10)
                .IsUnicode(false)
                .HasColumnName("code");
            entity.Property(e => e.Name)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__roles__3213E83F041A35C0");

            entity.ToTable("roles");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Code)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("code");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("name");
        });

        modelBuilder.Entity<Season>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__seasons__3213E83FAC2DBFE3");

            entity.ToTable("seasons");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.EndDate).HasColumnName("end_date");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.StartDate).HasColumnName("start_date");
        });

        modelBuilder.Entity<Team>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__teams__3213E83F43167DA9");

            entity.ToTable("teams");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.BadgeUrl)
                .IsUnicode(false)
                .HasColumnName("badge_url");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.Name)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
        });

        modelBuilder.Entity<TeamMembership>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__team_mem__3213E83F1824F014");

            entity.ToTable("team_memberships");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.JoinedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("joined_at");
            entity.Property(e => e.LeftAt).HasColumnName("left_at");
            entity.Property(e => e.PrimaryPositionId).HasColumnName("primary_position_id");
            entity.Property(e => e.TeamId).HasColumnName("team_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.PrimaryPosition).WithMany(p => p.TeamMemberships)
                .HasForeignKey(d => d.PrimaryPositionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_tm_position");

            entity.HasOne(d => d.Team).WithMany(p => p.TeamMemberships)
                .HasForeignKey(d => d.TeamId)
                .HasConstraintName("FK_tm_team");

            entity.HasOne(d => d.User).WithMany(p => p.TeamMemberships)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_tm_user");
        });

        modelBuilder.Entity<TeamRole>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__team_rol__3213E83FE1E19A92");

            entity.ToTable("team_roles");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.GrantedBy).HasColumnName("granted_by");
            entity.Property(e => e.RoleId).HasColumnName("role_id");
            entity.Property(e => e.TeamId).HasColumnName("team_id");
            entity.Property(e => e.UserId).HasColumnName("user_id");

            entity.HasOne(d => d.GrantedByNavigation).WithMany(p => p.TeamRoleGrantedByNavigations)
                .HasForeignKey(d => d.GrantedBy)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_team_roles_granted_by");

            entity.HasOne(d => d.Role).WithMany(p => p.TeamRoles)
                .HasForeignKey(d => d.RoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_team_roles_role");

            entity.HasOne(d => d.Team).WithMany(p => p.TeamRoles)
                .HasForeignKey(d => d.TeamId)
                .HasConstraintName("FK_team_roles_team");

            entity.HasOne(d => d.User).WithMany(p => p.TeamRoleUsers)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK_team_roles_user");
        });

        modelBuilder.Entity<TeamStat>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__team_sta__3213E83FD303C042");

            entity.ToTable("team_stats");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CleanSheets).HasColumnName("clean_sheets");
            entity.Property(e => e.Draws).HasColumnName("draws");
            entity.Property(e => e.GoalsAgainst).HasColumnName("goals_against");
            entity.Property(e => e.GoalsFor).HasColumnName("goals_for");
            entity.Property(e => e.LastCalculatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("last_calculated_at");
            entity.Property(e => e.Losses).HasColumnName("losses");
            entity.Property(e => e.Played).HasColumnName("played");
            entity.Property(e => e.SeasonId).HasColumnName("season_id");
            entity.Property(e => e.TeamId).HasColumnName("team_id");
            entity.Property(e => e.Wins).HasColumnName("wins");

            entity.HasOne(d => d.Season).WithMany(p => p.TeamStats)
                .HasForeignKey(d => d.SeasonId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_team_stats_season");

            entity.HasOne(d => d.Team).WithMany(p => p.TeamStats)
                .HasForeignKey(d => d.TeamId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_team_stats_team");
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__users__3213E83FA3FD38B6");

            entity.ToTable("users");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("created_at");
            entity.Property(e => e.DisplayPhotoUrl)
                .IsUnicode(false)
                .HasColumnName("display_photo_url");
            entity.Property(e => e.FirstName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("first_name");
            entity.Property(e => e.IsActive)
                .HasDefaultValue(true)
                .HasColumnName("is_active");
            entity.Property(e => e.LastName)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("last_name");
            entity.Property(e => e.UpdatedAt)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime")
                .HasColumnName("updated_at");
            entity.Property(e => e.Username)
                .HasMaxLength(255)
                .IsUnicode(false)
                .HasColumnName("username");
        });

        modelBuilder.Entity<Venue>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("PK__venues__3213E83F32DBFA8D");

            entity.ToTable("venues");

            entity.Property(e => e.Id).HasColumnName("id");
            entity.Property(e => e.Address)
                .HasColumnType("text")
                .HasColumnName("address");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.TeamId).HasColumnName("team_id");

            entity.HasOne(d => d.Team).WithMany(p => p.Venues)
                .HasForeignKey(d => d.TeamId)
                .OnDelete(DeleteBehavior.SetNull)
                .HasConstraintName("FK_venues_team");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
