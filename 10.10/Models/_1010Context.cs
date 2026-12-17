using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace App10.Models;

public partial class _1010Context : DbContext
{
    public _1010Context()
    {
    }

    public _1010Context(DbContextOptions<_1010Context> options)
        : base(options)
    {
    }

    public virtual DbSet<Заявка> Заявкаs { get; set; }

    public virtual DbSet<КатегорияКомпЩего> КатегорияКомпЩегоs { get; set; }

    public virtual DbSet<КатегорияУстройства> КатегорияУстройстваs { get; set; }

    public virtual DbSet<Комплектующее> Комплектующееs { get; set; }

    public virtual DbSet<МодельУстрВа> МодельУстрВаs { get; set; }

    public virtual DbSet<Пользователь> Пользовательs { get; set; }

    public virtual DbSet<ПоступлениеКомплектующего> ПоступлениеКомплектующегоs { get; set; }

    public virtual DbSet<ПроизводительУстрВа> ПроизводительУстрВаs { get; set; }

    public virtual DbSet<РасходКомплектующихНаЗаявку> РасходКомплектующихНаЗаявкуs { get; set; }

    public virtual DbSet<Роль> Рольs { get; set; }

    public virtual DbSet<СтатусЗаявки> СтатусЗаявкиs { get; set; }

    public virtual DbSet<УстройстваКлиента> УстройстваКлиентаs { get; set; }

    public virtual DbSet<УчетныеДанные> УчетныеДанныеs { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseNpgsql("Host=localhost;Port=5432;Database=10.10;Username=postgres;Password=postgres;SSL Mode=Disable");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Заявка>(entity =>
        {
            entity.HasKey(e => e.КодЗаявки).HasName("Заявка_pkey");

            entity.ToTable("Заявка");

            entity.Property(e => e.КодЗаявки).HasColumnName("Код_заявки");
            entity.Property(e => e.ДатаИВремяЗаявки)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone")
                .HasColumnName("Дата_и_время_заявки");
            entity.Property(e => e.КодСтатусаЗаявки).HasColumnName("Код_статуса_заявки");
            entity.Property(e => e.СерНомерУстройства)
                .HasColumnType("character varying")
                .HasColumnName("Сер_номер_устройства");

            entity.HasOne(d => d.КодСтатусаЗаявкиNavigation).WithMany(p => p.Заявкаs)
                .HasForeignKey(d => d.КодСтатусаЗаявки)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Заявка_Код_статуса_заявки_fkey");

            entity.HasOne(d => d.СерНомерУстройстваNavigation).WithMany(p => p.Заявкаs)
                .HasForeignKey(d => d.СерНомерУстройства)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Заявка_Сер_номер_устройства_fkey");
        });

        modelBuilder.Entity<КатегорияКомпЩего>(entity =>
        {
            entity.HasKey(e => e.Код).HasName("Категория_комп_щего_pkey");

            entity.ToTable("Категория_комп_щего");

            entity.Property(e => e.Наименование).HasColumnType("character varying");
        });

        modelBuilder.Entity<КатегорияУстройства>(entity =>
        {
            entity.HasKey(e => e.Код).HasName("Категория_устройства_pkey");

            entity.ToTable("Категория_устройства");

            entity.Property(e => e.Наименование).HasColumnType("character varying");
        });

        modelBuilder.Entity<Комплектующее>(entity =>
        {
            entity.HasKey(e => e.Код).HasName("Комплектующее_pkey");

            entity.ToTable("Комплектующее");

            entity.Property(e => e.КодКатегории).HasColumnName("Код_категории");
            entity.Property(e => e.Наименование).HasColumnType("character varying");

            entity.HasOne(d => d.КодКатегорииNavigation).WithMany(p => p.Комплектующееs)
                .HasForeignKey(d => d.КодКатегории)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Комплектующее_Код_категории_fkey");
        });

        modelBuilder.Entity<МодельУстрВа>(entity =>
        {
            entity.HasKey(e => e.Код).HasName("Модель_устр_ва_pkey");

            entity.ToTable("Модель_устр_ва");

            entity.Property(e => e.ГодВыпуска).HasColumnName("Год_выпуска");
            entity.Property(e => e.КодПроизводителя).HasColumnName("Код_производителя");
            entity.Property(e => e.Наименование).HasColumnType("character varying");

            entity.HasOne(d => d.КодПроизводителяNavigation).WithMany(p => p.МодельУстрВаs)
                .HasForeignKey(d => d.КодПроизводителя)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Модель_устр_ва_Код_производител_fkey");
        });

        modelBuilder.Entity<Пользователь>(entity =>
        {
            entity.HasKey(e => e.Код).HasName("Пользователь_pkey");

            entity.ToTable("Пользователь");

            entity.Property(e => e.КодРоли).HasColumnName("Код_роли");
            entity.Property(e => e.НомерТелефона)
                .HasColumnType("character varying")
                .HasColumnName("Номер_телефона");
            entity.Property(e => e.Фио)
                .HasColumnType("character varying")
                .HasColumnName("ФИО");

            entity.HasOne(d => d.КодРолиNavigation).WithMany(p => p.Пользовательs)
                .HasForeignKey(d => d.КодРоли)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Пользователь_Код_роли_fkey");
        });

        modelBuilder.Entity<ПоступлениеКомплектующего>(entity =>
        {
            entity.HasKey(e => e.Код).HasName("Поступление_комплектующего_pkey");

            entity.ToTable("Поступление_комплектующего");

            entity.Property(e => e.ДатаПоступления).HasColumnName("Дата_поступления");
            entity.Property(e => e.КодКомплектующего).HasColumnName("Код_комплектующего");

            entity.HasOne(d => d.КодКомплектующегоNavigation).WithMany(p => p.ПоступлениеКомплектующегоs)
                .HasForeignKey(d => d.КодКомплектующего)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Поступление_ком_Код_комплектую_fkey");
        });

        modelBuilder.Entity<ПроизводительУстрВа>(entity =>
        {
            entity.HasKey(e => e.Код).HasName("Производитель_устр_ва_pkey");

            entity.ToTable("Производитель_устр_ва");

            entity.Property(e => e.Наименование).HasColumnType("character varying");
        });

        modelBuilder.Entity<РасходКомплектующихНаЗаявку>(entity =>
        {
            entity.HasKey(e => e.Код).HasName("Расход_комплектующих_на_заявку_pkey");

            entity.ToTable("Расход_комплектующих_на_заявку");

            entity.Property(e => e.Код).HasDefaultValueSql("nextval('\"Расход_комплектующих_на_зая_Код_seq\"'::regclass)");
            entity.Property(e => e.КодЗаявки).HasColumnName("Код_заявки");
            entity.Property(e => e.КодКомплектующего).HasColumnName("Код_комплектующего");

            entity.HasOne(d => d.КодЗаявкиNavigation).WithMany(p => p.РасходКомплектующихНаЗаявкуs)
                .HasForeignKey(d => d.КодЗаявки)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Расход_комплектующи_Код_заявки_fkey");

            entity.HasOne(d => d.КодКомплектующегоNavigation).WithMany(p => p.РасходКомплектующихНаЗаявкуs)
                .HasForeignKey(d => d.КодКомплектующего)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Расход_комплект_Код_комплектую_fkey");
        });

        modelBuilder.Entity<Роль>(entity =>
        {
            entity.HasKey(e => e.Код).HasName("Роль_pkey");

            entity.ToTable("Роль");

            entity.Property(e => e.Наименование).HasColumnType("character varying");
        });

        modelBuilder.Entity<СтатусЗаявки>(entity =>
        {
            entity.HasKey(e => e.Код).HasName("Статус_заявки_pkey");

            entity.ToTable("Статус_заявки");

            entity.Property(e => e.Наименование).HasColumnType("character varying");
        });

        modelBuilder.Entity<УстройстваКлиента>(entity =>
        {
            entity.HasKey(e => e.СерийныйНомер).HasName("Устройства_клиента_pkey");

            entity.ToTable("Устройства_клиента");

            entity.Property(e => e.СерийныйНомер)
                .HasColumnType("character varying")
                .HasColumnName("Серийный_номер");
            entity.Property(e => e.КодКатегории).HasColumnName("Код_категории");
            entity.Property(e => e.КодКлиента).HasColumnName("Код_клиента");
            entity.Property(e => e.КодМодели).HasColumnName("Код_модели");

            entity.HasOne(d => d.КодКатегорииNavigation).WithMany(p => p.УстройстваКлиентаs)
                .HasForeignKey(d => d.КодКатегории)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Устройства_клиен_Код_категории_fkey");

            entity.HasOne(d => d.КодКлиентаNavigation).WithMany(p => p.УстройстваКлиентаs)
                .HasForeignKey(d => d.КодКлиента)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Устройства_клиента_Код_клиента_fkey");

            entity.HasOne(d => d.КодМоделиNavigation).WithMany(p => p.УстройстваКлиентаs)
                .HasForeignKey(d => d.КодМодели)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("Устройства_клиента_Код_модели_fkey");
        });

        modelBuilder.Entity<УчетныеДанные>(entity =>
        {
            entity.HasKey(e => e.КодПользователя).HasName("Учетные_данные_pkey");

            entity.ToTable("Учетные_данные");

            entity.HasIndex(e => e.Логин, "Учетные_данные_Логин_key").IsUnique();

            entity.Property(e => e.КодПользователя)
                .ValueGeneratedNever()
                .HasColumnName("Код_пользователя");
            entity.Property(e => e.Логин).HasColumnType("character varying");
            entity.Property(e => e.Пароль).HasColumnType("character varying");

            entity.HasOne(d => d.КодПользователяNavigation).WithOne(p => p.УчетныеДанные)
                .HasForeignKey<УчетныеДанные>(d => d.КодПользователя)
                .HasConstraintName("Учетные_данные_Код_пользовател_fkey");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
