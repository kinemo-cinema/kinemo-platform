using System;
using System.Collections.Generic;
using KinemoPlatform.API.Shared.Infrastructure.Persistence.EFC.Configuration;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

#nullable disable

namespace KinemoPlatform.API.Migrations
{
    [DbContext(typeof(AppDbContext))]
    [Migration("20261130031329_ReserveSingleManagerAccount")]
    partial class ReserveSingleManagerAccount
    {
        protected override void BuildTargetModel(ModelBuilder modelBuilder)
        {
#pragma warning disable 612, 618
            modelBuilder
                .HasAnnotation("ProductVersion", "10.0.13")
                .HasAnnotation("Relational:MaxIdentifierLength", 64);

            modelBuilder.Entity("KinemoPlatform.API.Analytics.Domain.Model.Aggregates.Dashboard", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<DateTimeOffset?>("CreatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("created_at");

                    b.Property<DateTimeOffset>("GeneratedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("generated_at");

                    b.Property<DateTimeOffset>("PeriodEnd")
                        .HasColumnType("datetime")
                        .HasColumnName("period_end");

                    b.Property<DateTimeOffset>("PeriodStart")
                        .HasColumnType("datetime")
                        .HasColumnName("period_start");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("updated_at");

                    b.HasKey("Id")
                        .HasName("p_k_dashboards");

                    b.ToTable("dashboards");
                });

            modelBuilder.Entity("KinemoPlatform.API.Analytics.Domain.Model.Aggregates.OperationalReport", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<DateTimeOffset?>("CreatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("created_at");

                    b.Property<string>("ExportFormat")
                        .IsRequired()
                        .HasMaxLength(10)
                        .HasColumnType("varchar(10)")
                        .HasColumnName("export_format");

                    b.Property<DateTimeOffset>("GeneratedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("generated_at");

                    b.Property<DateTimeOffset>("PeriodEnd")
                        .HasColumnType("datetime")
                        .HasColumnName("period_end");

                    b.Property<DateTimeOffset>("PeriodStart")
                        .HasColumnType("datetime")
                        .HasColumnName("period_start");

                    b.Property<string>("ReportType")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("varchar(30)")
                        .HasColumnName("report_type");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("updated_at");

                    b.HasKey("Id")
                        .HasName("p_k_operational_reports");

                    b.ToTable("operational_reports");
                });

            modelBuilder.Entity("KinemoPlatform.API.Analytics.Domain.Model.Entities.IncidentSummary", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<int>("CriticalCount")
                        .HasColumnType("int")
                        .HasColumnName("critical_count");

                    b.Property<int>("DashboardId")
                        .HasColumnType("int")
                        .HasColumnName("dashboard_id");

                    b.Property<int>("HighCount")
                        .HasColumnType("int")
                        .HasColumnName("high_count");

                    b.Property<int>("LowCount")
                        .HasColumnType("int")
                        .HasColumnName("low_count");

                    b.Property<int>("MediumCount")
                        .HasColumnType("int")
                        .HasColumnName("medium_count");

                    b.Property<int>("TotalIncidents")
                        .HasColumnType("int")
                        .HasColumnName("total_incidents");

                    b.HasKey("Id")
                        .HasName("p_k_incident_summaries");

                    b.HasIndex("DashboardId")
                        .HasDatabaseName("i_x_incident_summaries_dashboard_id");

                    b.ToTable("incident_summaries");
                });

            modelBuilder.Entity("KinemoPlatform.API.Analytics.Domain.Model.Entities.OperationalMetric", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<int>("DashboardId")
                        .HasColumnType("int")
                        .HasColumnName("dashboard_id");

                    b.Property<string>("MetricType")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("varchar(30)")
                        .HasColumnName("metric_type");

                    b.Property<decimal>("MetricValue")
                        .HasColumnType("decimal(18,2)")
                        .HasColumnName("metric_value");

                    b.Property<DateTimeOffset>("PeriodEnd")
                        .HasColumnType("datetime")
                        .HasColumnName("period_end");

                    b.Property<DateTimeOffset>("PeriodStart")
                        .HasColumnType("datetime")
                        .HasColumnName("period_start");

                    b.HasKey("Id")
                        .HasName("p_k_operational_metrics");

                    b.HasIndex("DashboardId")
                        .HasDatabaseName("i_x_operational_metrics_dashboard_id");

                    b.ToTable("operational_metrics");
                });

            modelBuilder.Entity("KinemoPlatform.API.Analytics.Domain.Model.Entities.RoomPerformance", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<int>("DashboardId")
                        .HasColumnType("int")
                        .HasColumnName("dashboard_id");

                    b.Property<int>("IncidentCount")
                        .HasColumnType("int")
                        .HasColumnName("incident_count");

                    b.Property<decimal>("OperatingHours")
                        .HasColumnType("decimal(18,2)")
                        .HasColumnName("operating_hours");

                    b.Property<int>("RoomId")
                        .HasColumnType("int")
                        .HasColumnName("room_id");

                    b.Property<int>("TotalShows")
                        .HasColumnType("int")
                        .HasColumnName("total_shows");

                    b.HasKey("Id")
                        .HasName("p_k_room_performances");

                    b.HasIndex("DashboardId")
                        .HasDatabaseName("i_x_room_performances_dashboard_id");

                    b.ToTable("room_performances");
                });

            modelBuilder.Entity("KinemoPlatform.API.Execution.Domain.Model.Aggregates.ShowExecution", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<DateTimeOffset?>("CreatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("created_at");

                    b.Property<DateTimeOffset?>("FinishedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("finished_at");

                    b.Property<int>("SensoryContentId")
                        .HasColumnType("int")
                        .HasColumnName("sensory_content_id");

                    b.Property<int>("ShowId")
                        .HasColumnType("int")
                        .HasColumnName("show_id");

                    b.Property<DateTimeOffset>("StartedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("started_at");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("varchar(30)")
                        .HasColumnName("status");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("updated_at");

                    b.HasKey("Id")
                        .HasName("p_k_show_executions");

                    b.ToTable("show_executions");
                });

            modelBuilder.Entity("KinemoPlatform.API.Execution.Domain.Model.Entities.EmergencyEvent", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<int>("ExecutionId")
                        .HasColumnType("int")
                        .HasColumnName("execution_id");

                    b.Property<string>("Reason")
                        .IsRequired()
                        .HasMaxLength(500)
                        .HasColumnType("varchar(500)")
                        .HasColumnName("reason");

                    b.Property<DateTimeOffset?>("ResolvedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("resolved_at");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("varchar(20)")
                        .HasColumnName("status");

                    b.Property<DateTimeOffset>("TriggeredAt")
                        .HasColumnType("datetime")
                        .HasColumnName("triggered_at");

                    b.HasKey("Id")
                        .HasName("p_k_emergency_events");

                    b.HasIndex("ExecutionId")
                        .HasDatabaseName("i_x_emergency_events_execution_id");

                    b.ToTable("emergency_events");
                });

            modelBuilder.Entity("KinemoPlatform.API.Execution.Domain.Model.Entities.HardwareExecutionLog", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<int>("ExecutionId")
                        .HasColumnType("int")
                        .HasColumnName("execution_id");

                    b.Property<string>("Message")
                        .IsRequired()
                        .HasMaxLength(1000)
                        .HasColumnType("varchar(1000)")
                        .HasColumnName("message");

                    b.Property<DateTimeOffset>("OccurredAt")
                        .HasColumnType("datetime")
                        .HasColumnName("occurred_at");

                    b.Property<string>("Severity")
                        .IsRequired()
                        .HasMaxLength(50)
                        .HasColumnType("varchar(50)")
                        .HasColumnName("severity");

                    b.HasKey("Id")
                        .HasName("p_k_hardware_execution_logs");

                    b.HasIndex("ExecutionId")
                        .HasDatabaseName("i_x_hardware_execution_logs_execution_id");

                    b.ToTable("hardware_execution_logs");
                });

            modelBuilder.Entity("KinemoPlatform.API.Execution.Domain.Model.Entities.SensorySequence", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<long>("ActualTimeCode")
                        .HasColumnType("bigint")
                        .HasColumnName("actual_time_code");

                    b.Property<long>("CurrentTimeCode")
                        .HasColumnType("bigint")
                        .HasColumnName("current_time_code");

                    b.Property<int>("ExecutionId")
                        .HasColumnType("int")
                        .HasColumnName("execution_id");

                    b.Property<int>("SensoryTrackId")
                        .HasColumnType("int")
                        .HasColumnName("sensory_track_id");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("varchar(20)")
                        .HasColumnName("status");

                    b.HasKey("Id")
                        .HasName("p_k_sensory_sequences");

                    b.HasIndex("ExecutionId")
                        .HasDatabaseName("i_x_sensory_sequences_execution_id");

                    b.ToTable("sensory_sequences");
                });

            modelBuilder.Entity("KinemoPlatform.API.Execution.Domain.Model.Entities.SynchronizationEvent", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<long>("ActualTimeCode")
                        .HasColumnType("bigint")
                        .HasColumnName("actual_time_code");

                    b.Property<long>("DriftMilliseconds")
                        .HasColumnType("bigint")
                        .HasColumnName("drift_milliseconds");

                    b.Property<string>("EventType")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("varchar(100)")
                        .HasColumnName("event_type");

                    b.Property<int>("ExecutionId")
                        .HasColumnType("int")
                        .HasColumnName("execution_id");

                    b.Property<long>("ExpectedTimeCode")
                        .HasColumnType("bigint")
                        .HasColumnName("expected_time_code");

                    b.Property<DateTimeOffset>("OccurredAt")
                        .HasColumnType("datetime")
                        .HasColumnName("occurred_at");

                    b.HasKey("Id")
                        .HasName("p_k_synchronization_events");

                    b.HasIndex("ExecutionId")
                        .HasDatabaseName("i_x_synchronization_events_execution_id");

                    b.ToTable("synchronization_events");
                });

            modelBuilder.Entity("KinemoPlatform.API.Iam.Domain.Model.Aggregates.User", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<DateTimeOffset?>("CreatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("created_at");

                    b.Property<string>("NormalizedUsername")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("varchar(100)")
                        .HasColumnName("normalized_username");

                    b.Property<string>("PasswordHash")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("varchar(100)")
                        .HasColumnName("password_hash");

                    b.Property<DateTime?>("PasswordSetupExpiresAt")
                        .HasColumnType("datetime(6)")
                        .HasColumnName("password_setup_expires_at");

                    b.Property<string>("PasswordSetupHash")
                        .HasMaxLength(64)
                        .HasColumnType("varchar(64)")
                        .HasColumnName("password_setup_hash");

                    b.Property<string>("Role")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("varchar(20)")
                        .HasColumnName("role");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("updated_at");

                    b.Property<string>("Username")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("varchar(100)")
                        .HasColumnName("username");

                    b.HasKey("Id")
                        .HasName("p_k_iam_users");

                    b.HasIndex("NormalizedUsername")
                        .IsUnique()
                        .HasDatabaseName("i_x_iam_users_normalized_username");

                    b.ToTable("iam_users", null, t =>
                        {
                            t.HasCheckConstraint("ck_iam_single_manager", "role <> 'Manager' OR normalized_username = 'GERENTE@GMAIL.COM'");
                        });
                });

            modelBuilder.Entity("KinemoPlatform.API.Iam.Domain.Model.Entities.TokenSession", b =>
                {
                    b.Property<string>("Id")
                        .HasMaxLength(32)
                        .HasColumnType("varchar(32)")
                        .HasColumnName("id");

                    b.Property<DateTime>("ExpiresAt")
                        .HasColumnType("datetime(6)")
                        .HasColumnName("expires_at");

                    b.Property<DateTime?>("RevokedAt")
                        .HasColumnType("datetime(6)")
                        .HasColumnName("revoked_at");

                    b.Property<int>("UserId")
                        .HasColumnType("int")
                        .HasColumnName("user_id");

                    b.HasKey("Id")
                        .HasName("p_k_iam_token_sessions");

                    b.HasIndex("ExpiresAt")
                        .HasDatabaseName("i_x_iam_token_sessions_expires_at");

                    b.HasIndex("UserId")
                        .HasDatabaseName("i_x_iam_token_sessions_user_id");

                    b.ToTable("iam_token_sessions", (string)null);
                });

            modelBuilder.Entity("KinemoPlatform.API.Maintenance.Domain.Model.Aggregates.Equipment", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<int>("AccumulatedHours")
                        .HasColumnType("int")
                        .HasColumnName("accumulated_hours");

                    b.Property<DateTimeOffset?>("CreatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("created_at");

                    b.Property<string>("EquipmentType")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("varchar(30)")
                        .HasColumnName("equipment_type");

                    b.Property<DateTimeOffset>("InstallationDate")
                        .HasColumnType("datetime")
                        .HasColumnName("installation_date");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("varchar(150)")
                        .HasColumnName("name");

                    b.Property<int>("RoomId")
                        .HasColumnType("int")
                        .HasColumnName("room_id");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("varchar(30)")
                        .HasColumnName("status");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("updated_at");

                    b.Property<int>("UsefulLifeHours")
                        .HasColumnType("int")
                        .HasColumnName("useful_life_hours");

                    b.HasKey("Id")
                        .HasName("p_k_equipment");

                    b.ToTable("equipment");
                });

            modelBuilder.Entity("KinemoPlatform.API.Maintenance.Domain.Model.Aggregates.MaintenanceOrder", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<DateTimeOffset?>("CompletedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("completed_at");

                    b.Property<string>("CompletionNotes")
                        .HasMaxLength(1000)
                        .HasColumnType("varchar(1000)")
                        .HasColumnName("completion_notes");

                    b.Property<DateTimeOffset?>("CreatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("created_at");

                    b.Property<int>("EquipmentId")
                        .HasColumnType("int")
                        .HasColumnName("equipment_id");

                    b.Property<int?>("IncidentId")
                        .HasColumnType("int")
                        .HasColumnName("incident_id");

                    b.Property<string>("MaintenanceType")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("varchar(20)")
                        .HasColumnName("maintenance_type");

                    b.Property<DateTimeOffset>("ScheduledDate")
                        .HasColumnType("datetime")
                        .HasColumnName("scheduled_date");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("varchar(20)")
                        .HasColumnName("status");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("updated_at");

                    b.HasKey("Id")
                        .HasName("p_k_maintenance_orders");

                    b.ToTable("maintenance_orders");
                });

            modelBuilder.Entity("KinemoPlatform.API.Maintenance.Domain.Model.Entities.ChannelTest", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<string>("EffectChannel")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("varchar(20)")
                        .HasColumnName("effect_channel");

                    b.Property<int>("EquipmentTestId")
                        .HasColumnType("int")
                        .HasColumnName("equipment_test_id");

                    b.Property<int>("Intensity")
                        .HasColumnType("int")
                        .HasColumnName("intensity");

                    b.Property<bool>("Successful")
                        .HasColumnType("tinyint(1)")
                        .HasColumnName("successful");

                    b.HasKey("Id")
                        .HasName("p_k_channel_tests");

                    b.HasIndex("EquipmentTestId")
                        .HasDatabaseName("i_x_channel_tests_equipment_test_id");

                    b.ToTable("channel_tests");
                });

            modelBuilder.Entity("KinemoPlatform.API.Maintenance.Domain.Model.Entities.EquipmentTest", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<int>("EquipmentId")
                        .HasColumnType("int")
                        .HasColumnName("equipment_id");

                    b.Property<string>("Observations")
                        .IsRequired()
                        .HasMaxLength(1000)
                        .HasColumnType("varchar(1000)")
                        .HasColumnName("observations");

                    b.Property<string>("Result")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("varchar(20)")
                        .HasColumnName("result");

                    b.Property<DateTimeOffset>("TestDate")
                        .HasColumnType("datetime")
                        .HasColumnName("test_date");

                    b.HasKey("Id")
                        .HasName("p_k_equipment_tests");

                    b.HasIndex("EquipmentId")
                        .HasDatabaseName("i_x_equipment_tests_equipment_id");

                    b.ToTable("equipment_tests");
                });

            modelBuilder.Entity("KinemoPlatform.API.Maintenance.Domain.Model.Entities.Incident", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<string>("Description")
                        .IsRequired()
                        .HasMaxLength(1000)
                        .HasColumnType("varchar(1000)")
                        .HasColumnName("description");

                    b.Property<int>("EquipmentId")
                        .HasColumnType("int")
                        .HasColumnName("equipment_id");

                    b.Property<DateTimeOffset>("ReportedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("reported_at");

                    b.Property<DateTimeOffset?>("ResolvedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("resolved_at");

                    b.Property<string>("Severity")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("varchar(20)")
                        .HasColumnName("severity");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("varchar(20)")
                        .HasColumnName("status");

                    b.HasKey("Id")
                        .HasName("p_k_incidents");

                    b.HasIndex("EquipmentId")
                        .HasDatabaseName("i_x_incidents_equipment_id");

                    b.ToTable("incidents");
                });

            modelBuilder.Entity("KinemoPlatform.API.Movies.Domain.Model.Aggregates.Movie", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<DateTimeOffset?>("CreatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("created_at");

                    b.Property<int>("DurationMinutes")
                        .HasColumnType("int")
                        .HasColumnName("duration_minutes");

                    b.Property<string>("Genre")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("varchar(30)")
                        .HasColumnName("genre");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("varchar(20)")
                        .HasColumnName("status");

                    b.Property<string>("Title")
                        .IsRequired()
                        .HasMaxLength(200)
                        .HasColumnType("varchar(200)")
                        .HasColumnName("title");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("updated_at");

                    b.HasKey("Id")
                        .HasName("p_k_movies");

                    b.HasIndex("Genre")
                        .HasDatabaseName("i_x_movies_genre");

                    b.HasIndex("Status")
                        .HasDatabaseName("i_x_movies_status");

                    b.HasIndex("Title")
                        .IsUnique()
                        .HasDatabaseName("i_x_movies_title");

                    b.ToTable("movies");
                });

            modelBuilder.Entity("KinemoPlatform.API.Movies.Domain.Model.Entities.ConfigurationHistoryEntry", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<DateTimeOffset>("ChangedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("changed_at");

                    b.Property<string>("NewIntensity")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("varchar(20)")
                        .HasColumnName("new_intensity");

                    b.Property<string>("PreviousIntensity")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("varchar(20)")
                        .HasColumnName("previous_intensity");

                    b.Property<int>("SensoryContentId")
                        .HasColumnType("int")
                        .HasColumnName("sensory_content_id");

                    b.HasKey("Id")
                        .HasName("p_k_configuration_history_entries");

                    b.HasIndex("SensoryContentId")
                        .HasDatabaseName("i_x_configuration_history_entries_sensory_content_id");

                    b.ToTable("configuration_history_entries");
                });

            modelBuilder.Entity("KinemoPlatform.API.Movies.Domain.Model.Entities.SensoryContent", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<DateTimeOffset?>("CreatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("created_at");

                    b.Property<string>("IntensityLevel")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("varchar(20)")
                        .HasColumnName("intensity_level");

                    b.Property<int>("MovieId")
                        .HasColumnType("int")
                        .HasColumnName("movie_id");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("varchar(20)")
                        .HasColumnName("status");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("updated_at");

                    b.HasKey("Id")
                        .HasName("p_k_sensory_contents");

                    b.HasIndex("MovieId")
                        .IsUnique()
                        .HasDatabaseName("i_x_sensory_contents_movie_id");

                    b.ToTable("sensory_contents");
                });

            modelBuilder.Entity("KinemoPlatform.API.Movies.Domain.Model.Entities.SensoryTrack", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<int>("DurationSeconds")
                        .HasColumnType("int")
                        .HasColumnName("duration_seconds");

                    b.Property<string>("EffectType")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("varchar(20)")
                        .HasColumnName("effect_type");

                    b.Property<string>("FilePath")
                        .IsRequired()
                        .HasMaxLength(500)
                        .HasColumnType("varchar(500)")
                        .HasColumnName("file_path");

                    b.Property<int>("SensoryContentId")
                        .HasColumnType("int")
                        .HasColumnName("sensory_content_id");

                    b.HasKey("Id")
                        .HasName("p_k_sensory_tracks");

                    b.HasIndex("SensoryContentId")
                        .HasDatabaseName("i_x_sensory_tracks_sensory_content_id");

                    b.ToTable("sensory_tracks");
                });

            modelBuilder.Entity("KinemoPlatform.API.Rooms.Domain.Model.Aggregates.Room", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<int>("Capacity")
                        .HasColumnType("int")
                        .HasColumnName("capacity");

                    b.Property<DateTimeOffset?>("CreatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("created_at");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("varchar(100)")
                        .HasColumnName("name");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("varchar(20)")
                        .HasColumnName("status");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("updated_at");

                    b.HasKey("Id")
                        .HasName("p_k_rooms");

                    b.HasIndex("Name")
                        .IsUnique()
                        .HasDatabaseName("i_x_rooms_name");

                    b.ToTable("rooms");
                });

            modelBuilder.Entity("KinemoPlatform.API.Rooms.Domain.Model.Entities.RoomBlock", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<bool>("Active")
                        .HasColumnType("tinyint(1)")
                        .HasColumnName("active");

                    b.Property<DateTimeOffset>("EndDateTime")
                        .HasColumnType("datetime")
                        .HasColumnName("end_date_time");

                    b.Property<string>("Reason")
                        .IsRequired()
                        .HasMaxLength(500)
                        .HasColumnType("varchar(500)")
                        .HasColumnName("reason");

                    b.Property<int>("RoomId")
                        .HasColumnType("int")
                        .HasColumnName("room_id");

                    b.Property<DateTimeOffset>("StartDateTime")
                        .HasColumnType("datetime")
                        .HasColumnName("start_date_time");

                    b.HasKey("Id")
                        .HasName("p_k_room_blocks");

                    b.HasIndex("RoomId")
                        .HasDatabaseName("i_x_room_blocks_room_id");

                    b.ToTable("room_blocks");
                });

            modelBuilder.Entity("KinemoPlatform.API.Rooms.Domain.Model.Entities.RoomInspection", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<DateTimeOffset>("InspectedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("inspected_at");

                    b.Property<string>("Observations")
                        .IsRequired()
                        .HasMaxLength(1000)
                        .HasColumnType("varchar(1000)")
                        .HasColumnName("observations");

                    b.Property<string>("Result")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("varchar(20)")
                        .HasColumnName("result");

                    b.Property<int>("RoomId")
                        .HasColumnType("int")
                        .HasColumnName("room_id");

                    b.HasKey("Id")
                        .HasName("p_k_room_inspections");

                    b.HasIndex("RoomId")
                        .HasDatabaseName("i_x_room_inspections_room_id");

                    b.ToTable("room_inspections");
                });

            modelBuilder.Entity("KinemoPlatform.API.Scheduling.Domain.Model.Aggregates.Show", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<DateTimeOffset?>("CreatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("created_at");

                    b.Property<int>("MovieId")
                        .HasColumnType("int")
                        .HasColumnName("movie_id");

                    b.Property<int>("RoomId")
                        .HasColumnType("int")
                        .HasColumnName("room_id");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("varchar(20)")
                        .HasColumnName("status");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("updated_at");

                    b.ComplexProperty(typeof(Dictionary<string, object>), "TimeSlot", "KinemoPlatform.API.Scheduling.Domain.Model.Aggregates.Show.TimeSlot#TimeSlot", b1 =>
                        {
                            b1.IsRequired();

                            b1.Property<DateTimeOffset>("EndDateTime")
                                .HasColumnType("datetime")
                                .HasColumnName("end_datetime");

                            b1.Property<DateTimeOffset>("StartDateTime")
                                .HasColumnType("datetime")
                                .HasColumnName("start_datetime");
                        });

                    b.HasKey("Id")
                        .HasName("p_k_shows");

                    b.ToTable("shows");
                });

            modelBuilder.Entity("KinemoPlatform.API.Scheduling.Domain.Model.Entities.ScheduleConflict", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<int>("ConflictingShowId")
                        .HasColumnType("int")
                        .HasColumnName("conflicting_show_id");

                    b.Property<string>("Description")
                        .IsRequired()
                        .HasMaxLength(500)
                        .HasColumnType("varchar(500)")
                        .HasColumnName("description");

                    b.Property<DateTimeOffset>("DetectedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("detected_at");

                    b.Property<bool>("Resolved")
                        .HasColumnType("tinyint(1)")
                        .HasColumnName("resolved");

                    b.Property<DateTimeOffset?>("ResolvedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("resolved_at");

                    b.Property<int>("ShowId")
                        .HasColumnType("int")
                        .HasColumnName("show_id");

                    b.HasKey("Id")
                        .HasName("p_k_schedule_conflicts");

                    b.HasIndex("ConflictingShowId")
                        .HasDatabaseName("i_x_schedule_conflicts_conflicting_show_id");

                    b.HasIndex("ShowId")
                        .HasDatabaseName("i_x_schedule_conflicts_show_id");

                    b.ToTable("schedule_conflicts");
                });

            modelBuilder.Entity("KinemoPlatform.API.Seats.Domain.Model.Aggregates.SeatAllocation", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<DateTimeOffset?>("CreatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("created_at");

                    b.Property<int>("ShowId")
                        .HasColumnType("int")
                        .HasColumnName("show_id");

                    b.Property<string>("Status")
                        .IsRequired()
                        .ValueGeneratedOnAdd()
                        .HasMaxLength(20)
                        .HasColumnType("varchar(20)")
                        .HasDefaultValue("Pending")
                        .HasColumnName("status");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("updated_at");

                    b.HasKey("Id")
                        .HasName("p_k_seat_allocations");

                    b.HasIndex("ShowId")
                        .IsUnique()
                        .HasDatabaseName("i_x_seat_allocations_show_id");

                    b.ToTable("seat_allocations");
                });

            modelBuilder.Entity("KinemoPlatform.API.Seats.Domain.Model.Entities.ManualIntervention", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<DateTimeOffset>("InterventionDate")
                        .HasColumnType("datetime")
                        .HasColumnName("intervention_date");

                    b.Property<int>("OperatorId")
                        .HasColumnType("int")
                        .HasColumnName("operator_id");

                    b.Property<string>("Reason")
                        .IsRequired()
                        .HasMaxLength(500)
                        .HasColumnType("varchar(500)")
                        .HasColumnName("reason");

                    b.Property<int>("SeatAllocationId")
                        .HasColumnType("int")
                        .HasColumnName("seat_allocation_id");

                    b.Property<int>("SeatNumber")
                        .HasColumnType("int")
                        .HasColumnName("seat_number");

                    b.HasKey("Id")
                        .HasName("p_k_manual_interventions");

                    b.HasIndex("SeatAllocationId")
                        .HasDatabaseName("i_x_manual_interventions_seat_allocation_id");

                    b.ToTable("manual_interventions");
                });

            modelBuilder.Entity("KinemoPlatform.API.Seats.Domain.Model.Entities.ShowSeat", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<bool>("Enabled")
                        .HasColumnType("tinyint(1)")
                        .HasColumnName("enabled");

                    b.Property<int>("SeatAllocationId")
                        .HasColumnType("int")
                        .HasColumnName("seat_allocation_id");

                    b.Property<int>("SeatNumber")
                        .HasColumnType("int")
                        .HasColumnName("seat_number");

                    b.Property<bool>("Sold")
                        .HasColumnType("tinyint(1)")
                        .HasColumnName("sold");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("varchar(20)")
                        .HasColumnName("status");

                    b.HasKey("Id")
                        .HasName("p_k_show_seats");

                    b.HasIndex("SeatAllocationId")
                        .HasDatabaseName("i_x_show_seats_seat_allocation_id");

                    b.ToTable("show_seats");
                });

            modelBuilder.Entity("KinemoPlatform.API.Subscriptions.Domain.Model.Aggregates.Subscription", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<int>("CinemaId")
                        .HasColumnType("int")
                        .HasColumnName("cinema_id");

                    b.Property<DateTimeOffset?>("CreatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("created_at");

                    b.Property<DateTimeOffset>("EndDate")
                        .HasColumnType("datetime")
                        .HasColumnName("end_date");

                    b.Property<int>("PlanId")
                        .HasColumnType("int")
                        .HasColumnName("plan_id");

                    b.Property<DateTimeOffset>("StartDate")
                        .HasColumnType("datetime")
                        .HasColumnName("start_date");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("varchar(20)")
                        .HasColumnName("status");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("updated_at");

                    b.HasKey("Id")
                        .HasName("p_k_subscriptions");

                    b.ToTable("subscriptions");
                });

            modelBuilder.Entity("KinemoPlatform.API.Subscriptions.Domain.Model.Aggregates.SubscriptionPlan", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<DateTimeOffset?>("CreatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("created_at");

                    b.Property<int>("MaxScreens")
                        .HasColumnType("int")
                        .HasColumnName("max_screens");

                    b.Property<string>("Name")
                        .IsRequired()
                        .HasMaxLength(100)
                        .HasColumnType("varchar(100)")
                        .HasColumnName("name");

                    b.Property<string>("PlanType")
                        .IsRequired()
                        .HasMaxLength(30)
                        .HasColumnType("varchar(30)")
                        .HasColumnName("plan_type");

                    b.Property<decimal>("Price")
                        .HasPrecision(10, 2)
                        .HasColumnType("decimal(10,2)")
                        .HasColumnName("price");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("updated_at");

                    b.HasKey("Id")
                        .HasName("p_k_subscription_plans");

                    b.HasIndex("Name")
                        .IsUnique()
                        .HasDatabaseName("i_x_subscription_plans_name");

                    b.ToTable("subscription_plans");
                });

            modelBuilder.Entity("KinemoPlatform.API.Subscriptions.Domain.Model.Entities.PaymentTransaction", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<decimal>("Amount")
                        .HasPrecision(10, 2)
                        .HasColumnType("decimal(10,2)")
                        .HasColumnName("amount");

                    b.Property<DateTimeOffset>("ProcessedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("processed_at");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("varchar(20)")
                        .HasColumnName("status");

                    b.Property<int>("SubscriptionId")
                        .HasColumnType("int")
                        .HasColumnName("subscription_id");

                    b.HasKey("Id")
                        .HasName("p_k_payment_transactions");

                    b.HasIndex("SubscriptionId")
                        .HasDatabaseName("i_x_payment_transactions_subscription_id");

                    b.ToTable("payment_transactions");
                });

            modelBuilder.Entity("KinemoPlatform.API.Subscriptions.Domain.Model.Entities.SubscriptionUpgrade", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<DateTimeOffset>("ChangedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("changed_at");

                    b.Property<int>("NewPlanId")
                        .HasColumnType("int")
                        .HasColumnName("new_plan_id");

                    b.Property<int>("OldPlanId")
                        .HasColumnType("int")
                        .HasColumnName("old_plan_id");

                    b.Property<int>("SubscriptionId")
                        .HasColumnType("int")
                        .HasColumnName("subscription_id");

                    b.HasKey("Id")
                        .HasName("p_k_subscription_upgrades");

                    b.HasIndex("SubscriptionId")
                        .HasDatabaseName("i_x_subscription_upgrades_subscription_id");

                    b.ToTable("subscription_upgrades");
                });

            modelBuilder.Entity("KinemoPlatform.API.Ticketing.Domain.Model.Aggregates.TicketingIntegration", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<int>("CinemaId")
                        .HasColumnType("int")
                        .HasColumnName("cinema_id");

                    b.Property<DateTimeOffset?>("CreatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("created_at");

                    b.Property<DateTimeOffset?>("LastConnectionAt")
                        .HasColumnType("datetime")
                        .HasColumnName("last_connection_at");

                    b.Property<string>("ProviderName")
                        .IsRequired()
                        .HasMaxLength(150)
                        .HasColumnType("varchar(150)")
                        .HasColumnName("provider_name");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("varchar(20)")
                        .HasColumnName("status");

                    b.Property<DateTimeOffset?>("UpdatedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("updated_at");

                    b.HasKey("Id")
                        .HasName("p_k_ticketing_integrations");

                    b.ToTable("ticketing_integrations");
                });

            modelBuilder.Entity("KinemoPlatform.API.Ticketing.Domain.Model.Entities.ShowOccupancy", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<int>("IntegrationId")
                        .HasColumnType("int")
                        .HasColumnName("integration_id");

                    b.Property<int>("OccupiedSeats")
                        .HasColumnType("int")
                        .HasColumnName("occupied_seats");

                    b.Property<int>("ShowId")
                        .HasColumnType("int")
                        .HasColumnName("show_id");

                    b.Property<DateTimeOffset>("SynchronizedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("synchronized_at");

                    b.Property<int>("TotalSeats")
                        .HasColumnType("int")
                        .HasColumnName("total_seats");

                    b.HasKey("Id")
                        .HasName("p_k_show_occupancies");

                    b.HasIndex("IntegrationId")
                        .HasDatabaseName("i_x_show_occupancies_integration_id");

                    b.ToTable("show_occupancies");
                });

            modelBuilder.Entity("KinemoPlatform.API.Ticketing.Domain.Model.Entities.SyncLog", b =>
                {
                    b.Property<int>("Id")
                        .ValueGeneratedOnAdd()
                        .HasColumnType("int")
                        .HasColumnName("id");

                    b.Property<string>("ErrorDetails")
                        .IsRequired()
                        .HasMaxLength(1000)
                        .HasColumnType("varchar(1000)")
                        .HasColumnName("error_details");

                    b.Property<DateTimeOffset>("ExecutedAt")
                        .HasColumnType("datetime")
                        .HasColumnName("executed_at");

                    b.Property<int>("IntegrationId")
                        .HasColumnType("int")
                        .HasColumnName("integration_id");

                    b.Property<int>("ShowId")
                        .HasColumnType("int")
                        .HasColumnName("show_id");

                    b.Property<string>("Status")
                        .IsRequired()
                        .HasMaxLength(20)
                        .HasColumnType("varchar(20)")
                        .HasColumnName("status");

                    b.HasKey("Id")
                        .HasName("p_k_sync_logs");

                    b.HasIndex("IntegrationId")
                        .HasDatabaseName("i_x_sync_logs_integration_id");

                    b.ToTable("sync_logs");
                });

            modelBuilder.Entity("KinemoPlatform.API.Analytics.Domain.Model.Entities.IncidentSummary", b =>
                {
                    b.HasOne("KinemoPlatform.API.Analytics.Domain.Model.Aggregates.Dashboard", null)
                        .WithMany("IncidentSummaries")
                        .HasForeignKey("DashboardId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_incident_sum_dashboards");
                });

            modelBuilder.Entity("KinemoPlatform.API.Analytics.Domain.Model.Entities.OperationalMetric", b =>
                {
                    b.HasOne("KinemoPlatform.API.Analytics.Domain.Model.Aggregates.Dashboard", null)
                        .WithMany("Metrics")
                        .HasForeignKey("DashboardId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_metrics_dashboards");
                });

            modelBuilder.Entity("KinemoPlatform.API.Analytics.Domain.Model.Entities.RoomPerformance", b =>
                {
                    b.HasOne("KinemoPlatform.API.Analytics.Domain.Model.Aggregates.Dashboard", null)
                        .WithMany("RoomPerformances")
                        .HasForeignKey("DashboardId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_room_perf_dashboards");
                });

            modelBuilder.Entity("KinemoPlatform.API.Execution.Domain.Model.Entities.EmergencyEvent", b =>
                {
                    b.HasOne("KinemoPlatform.API.Execution.Domain.Model.Aggregates.ShowExecution", null)
                        .WithMany("EmergencyEvents")
                        .HasForeignKey("ExecutionId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_emergency_events_executions");
                });

            modelBuilder.Entity("KinemoPlatform.API.Execution.Domain.Model.Entities.HardwareExecutionLog", b =>
                {
                    b.HasOne("KinemoPlatform.API.Execution.Domain.Model.Aggregates.ShowExecution", null)
                        .WithMany("HardwareLogs")
                        .HasForeignKey("ExecutionId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_hardware_logs_executions");
                });

            modelBuilder.Entity("KinemoPlatform.API.Execution.Domain.Model.Entities.SensorySequence", b =>
                {
                    b.HasOne("KinemoPlatform.API.Execution.Domain.Model.Aggregates.ShowExecution", null)
                        .WithMany("Sequences")
                        .HasForeignKey("ExecutionId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_sensory_sequences_executions");
                });

            modelBuilder.Entity("KinemoPlatform.API.Execution.Domain.Model.Entities.SynchronizationEvent", b =>
                {
                    b.HasOne("KinemoPlatform.API.Execution.Domain.Model.Aggregates.ShowExecution", null)
                        .WithMany("SyncEvents")
                        .HasForeignKey("ExecutionId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_sync_events_executions");
                });

            modelBuilder.Entity("KinemoPlatform.API.Iam.Domain.Model.Entities.TokenSession", b =>
                {
                    b.HasOne("KinemoPlatform.API.Iam.Domain.Model.Aggregates.User", null)
                        .WithMany()
                        .HasForeignKey("UserId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("f_k_iam_token_sessions_iam_users_user_id");
                });

            modelBuilder.Entity("KinemoPlatform.API.Maintenance.Domain.Model.Entities.ChannelTest", b =>
                {
                    b.HasOne("KinemoPlatform.API.Maintenance.Domain.Model.Entities.EquipmentTest", null)
                        .WithMany("ChannelTests")
                        .HasForeignKey("EquipmentTestId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_channel_tests_equipment_tests");
                });

            modelBuilder.Entity("KinemoPlatform.API.Maintenance.Domain.Model.Entities.EquipmentTest", b =>
                {
                    b.HasOne("KinemoPlatform.API.Maintenance.Domain.Model.Aggregates.Equipment", null)
                        .WithMany("Tests")
                        .HasForeignKey("EquipmentId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_equipment_tests_equipment");
                });

            modelBuilder.Entity("KinemoPlatform.API.Maintenance.Domain.Model.Entities.Incident", b =>
                {
                    b.HasOne("KinemoPlatform.API.Maintenance.Domain.Model.Aggregates.Equipment", null)
                        .WithMany("Incidents")
                        .HasForeignKey("EquipmentId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_incidents_equipment");
                });

            modelBuilder.Entity("KinemoPlatform.API.Movies.Domain.Model.Entities.ConfigurationHistoryEntry", b =>
                {
                    b.HasOne("KinemoPlatform.API.Movies.Domain.Model.Entities.SensoryContent", null)
                        .WithMany("History")
                        .HasForeignKey("SensoryContentId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_configuration_history_sensory_contents");
                });

            modelBuilder.Entity("KinemoPlatform.API.Movies.Domain.Model.Entities.SensoryContent", b =>
                {
                    b.HasOne("KinemoPlatform.API.Movies.Domain.Model.Aggregates.Movie", null)
                        .WithOne("SensoryContent")
                        .HasForeignKey("KinemoPlatform.API.Movies.Domain.Model.Entities.SensoryContent", "MovieId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_sensory_contents_movies");
                });

            modelBuilder.Entity("KinemoPlatform.API.Movies.Domain.Model.Entities.SensoryTrack", b =>
                {
                    b.HasOne("KinemoPlatform.API.Movies.Domain.Model.Entities.SensoryContent", null)
                        .WithMany("Tracks")
                        .HasForeignKey("SensoryContentId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_sensory_tracks_sensory_contents");
                });

            modelBuilder.Entity("KinemoPlatform.API.Rooms.Domain.Model.Entities.RoomBlock", b =>
                {
                    b.HasOne("KinemoPlatform.API.Rooms.Domain.Model.Aggregates.Room", null)
                        .WithMany("Blocks")
                        .HasForeignKey("RoomId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_room_blocks_rooms");
                });

            modelBuilder.Entity("KinemoPlatform.API.Rooms.Domain.Model.Entities.RoomInspection", b =>
                {
                    b.HasOne("KinemoPlatform.API.Rooms.Domain.Model.Aggregates.Room", null)
                        .WithMany("Inspections")
                        .HasForeignKey("RoomId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_room_inspections_rooms");
                });

            modelBuilder.Entity("KinemoPlatform.API.Scheduling.Domain.Model.Entities.ScheduleConflict", b =>
                {
                    b.HasOne("KinemoPlatform.API.Scheduling.Domain.Model.Aggregates.Show", null)
                        .WithMany()
                        .HasForeignKey("ConflictingShowId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_schedule_conflicts_shows_conflicting_id");

                    b.HasOne("KinemoPlatform.API.Scheduling.Domain.Model.Aggregates.Show", null)
                        .WithMany()
                        .HasForeignKey("ShowId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_schedule_conflicts_shows_show_id");
                });

            modelBuilder.Entity("KinemoPlatform.API.Seats.Domain.Model.Entities.ManualIntervention", b =>
                {
                    b.HasOne("KinemoPlatform.API.Seats.Domain.Model.Aggregates.SeatAllocation", null)
                        .WithMany("Interventions")
                        .HasForeignKey("SeatAllocationId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_manual_interventions_seat_allocations");
                });

            modelBuilder.Entity("KinemoPlatform.API.Seats.Domain.Model.Entities.ShowSeat", b =>
                {
                    b.HasOne("KinemoPlatform.API.Seats.Domain.Model.Aggregates.SeatAllocation", null)
                        .WithMany("ShowSeats")
                        .HasForeignKey("SeatAllocationId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_show_seats_seat_allocations");
                });

            modelBuilder.Entity("KinemoPlatform.API.Subscriptions.Domain.Model.Entities.PaymentTransaction", b =>
                {
                    b.HasOne("KinemoPlatform.API.Subscriptions.Domain.Model.Aggregates.Subscription", null)
                        .WithMany("Transactions")
                        .HasForeignKey("SubscriptionId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_payment_transactions_subscriptions");
                });

            modelBuilder.Entity("KinemoPlatform.API.Subscriptions.Domain.Model.Entities.SubscriptionUpgrade", b =>
                {
                    b.HasOne("KinemoPlatform.API.Subscriptions.Domain.Model.Aggregates.Subscription", null)
                        .WithMany("Upgrades")
                        .HasForeignKey("SubscriptionId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_subscription_upgrades_subscriptions");
                });

            modelBuilder.Entity("KinemoPlatform.API.Ticketing.Domain.Model.Entities.ShowOccupancy", b =>
                {
                    b.HasOne("KinemoPlatform.API.Ticketing.Domain.Model.Aggregates.TicketingIntegration", null)
                        .WithMany("Occupancies")
                        .HasForeignKey("IntegrationId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_show_occupancies_integrations");
                });

            modelBuilder.Entity("KinemoPlatform.API.Ticketing.Domain.Model.Entities.SyncLog", b =>
                {
                    b.HasOne("KinemoPlatform.API.Ticketing.Domain.Model.Aggregates.TicketingIntegration", null)
                        .WithMany("SyncLogs")
                        .HasForeignKey("IntegrationId")
                        .OnDelete(DeleteBehavior.Cascade)
                        .IsRequired()
                        .HasConstraintName("fk_sync_logs_integrations");
                });

            modelBuilder.Entity("KinemoPlatform.API.Analytics.Domain.Model.Aggregates.Dashboard", b =>
                {
                    b.Navigation("IncidentSummaries");

                    b.Navigation("Metrics");

                    b.Navigation("RoomPerformances");
                });

            modelBuilder.Entity("KinemoPlatform.API.Execution.Domain.Model.Aggregates.ShowExecution", b =>
                {
                    b.Navigation("EmergencyEvents");

                    b.Navigation("HardwareLogs");

                    b.Navigation("Sequences");

                    b.Navigation("SyncEvents");
                });

            modelBuilder.Entity("KinemoPlatform.API.Maintenance.Domain.Model.Aggregates.Equipment", b =>
                {
                    b.Navigation("Incidents");

                    b.Navigation("Tests");
                });

            modelBuilder.Entity("KinemoPlatform.API.Maintenance.Domain.Model.Entities.EquipmentTest", b =>
                {
                    b.Navigation("ChannelTests");
                });

            modelBuilder.Entity("KinemoPlatform.API.Movies.Domain.Model.Aggregates.Movie", b =>
                {
                    b.Navigation("SensoryContent")
                        .IsRequired();
                });

            modelBuilder.Entity("KinemoPlatform.API.Movies.Domain.Model.Entities.SensoryContent", b =>
                {
                    b.Navigation("History");

                    b.Navigation("Tracks");
                });

            modelBuilder.Entity("KinemoPlatform.API.Rooms.Domain.Model.Aggregates.Room", b =>
                {
                    b.Navigation("Blocks");

                    b.Navigation("Inspections");
                });

            modelBuilder.Entity("KinemoPlatform.API.Seats.Domain.Model.Aggregates.SeatAllocation", b =>
                {
                    b.Navigation("Interventions");

                    b.Navigation("ShowSeats");
                });

            modelBuilder.Entity("KinemoPlatform.API.Subscriptions.Domain.Model.Aggregates.Subscription", b =>
                {
                    b.Navigation("Transactions");

                    b.Navigation("Upgrades");
                });

            modelBuilder.Entity("KinemoPlatform.API.Ticketing.Domain.Model.Aggregates.TicketingIntegration", b =>
                {
                    b.Navigation("Occupancies");

                    b.Navigation("SyncLogs");
                });
#pragma warning restore 612, 618
        }
    }
}
