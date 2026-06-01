using AgroGestion.Domain.Entities;
using Microsoft.EntityFrameworkCore;


namespace AgroGestion.Infrastructure.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
    {
    }

    public DbSet<Rol> Roles => Set<Rol>();
    public DbSet<Usuario> Usuarios => Set<Usuario>();
    public DbSet<Parcela> Parcelas => Set<Parcela>();
    public DbSet<Cultivo> Cultivos => Set<Cultivo>();
    public DbSet<EstadoSiembra> EstadosSiembra => Set<EstadoSiembra>();
    public DbSet<Siembra> Siembras => Set<Siembra>();
    public DbSet<MetodoRiego> MetodosRiego => Set<MetodoRiego>();
    public DbSet<Riego> Riegos => Set<Riego>();
    public DbSet<Cosecha> Cosechas => Set<Cosecha>();
    public DbSet<UnidadMedida> UnidadesMedida => Set<UnidadMedida>();
    public DbSet<ProductoCosecha> ProductosCosecha => Set<ProductoCosecha>();
    public DbSet<Venta> Ventas => Set<Venta>();
    public DbSet<DetalleVenta> DetallesVenta => Set<DetalleVenta>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // =========================
        // TABLAS
        // =========================

        modelBuilder.Entity<Rol>().ToTable("roles");
        modelBuilder.Entity<Usuario>().ToTable("usuarios");
        modelBuilder.Entity<Parcela>().ToTable("parcelas");
        modelBuilder.Entity<Cultivo>().ToTable("cultivos");
        modelBuilder.Entity<EstadoSiembra>().ToTable("estados_siembra");
        modelBuilder.Entity<Siembra>().ToTable("siembras");
        modelBuilder.Entity<MetodoRiego>().ToTable("metodos_riego");
        modelBuilder.Entity<Riego>().ToTable("riegos");
        modelBuilder.Entity<Cosecha>().ToTable("cosechas");
        modelBuilder.Entity<UnidadMedida>().ToTable("unidades_medida");
        modelBuilder.Entity<ProductoCosecha>().ToTable("productos_cosecha");
        modelBuilder.Entity<Venta>().ToTable("ventas");
        modelBuilder.Entity<DetalleVenta>().ToTable("detalles_venta");

        // =========================
        // ROL
        // =========================

        modelBuilder.Entity<Rol>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(50);

            entity.HasIndex(e => e.Nombre)
                .IsUnique();
        });

        // =========================
        // USUARIO
        // =========================

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(e => e.Correo)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(e => e.PasswordHash)
                .IsRequired();

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.HasIndex(e => e.Correo)
                .IsUnique();

            entity.HasOne(e => e.Rol)
                .WithMany(r => r.Usuarios)
                .HasForeignKey(e => e.RolId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // =========================
        // PARCELA
        // =========================

        modelBuilder.Entity<Parcela>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.Ubicacion)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.SuperficieHa)
                .HasColumnType("decimal(10,2)")
                .IsRequired();

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.HasOne(e => e.Usuario)
                .WithMany(u => u.Parcelas)
                .HasForeignKey(e => e.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // =========================
        // CULTIVO
        // =========================

        modelBuilder.Entity<Cultivo>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(100);

            entity.Property(e => e.Descripcion)
                .HasColumnType("text");

            entity.Property(e => e.DiasEstimadosCosecha)
                .IsRequired();

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.HasIndex(e => e.Nombre)
                .IsUnique();
        });

        // =========================
        // ESTADO SIEMBRA
        // =========================

        modelBuilder.Entity<EstadoSiembra>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(50);
        });

        // =========================
        // SIEMBRA
        // =========================

        modelBuilder.Entity<Siembra>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.FechaInicio)
                .IsRequired();

            entity.Property(e => e.FechaEstimadaCosecha)
                .IsRequired();

            entity.Property(e => e.MotivoCancelacion)
                .HasColumnType("text");

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.HasOne(e => e.Parcela)
                .WithMany(p => p.Siembras)
                .HasForeignKey(e => e.ParcelaId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Cultivo)
                .WithMany(c => c.Siembras)
                .HasForeignKey(e => e.CultivoId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Usuario)
                .WithMany(u => u.Siembras)
                .HasForeignKey(e => e.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Estado)
                .WithMany(es => es.Siembras)
                .HasForeignKey(e => e.EstadoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // =========================
        // METODO RIEGO
        // =========================

        modelBuilder.Entity<MetodoRiego>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(50);
        });

        // =========================
        // RIEGO
        // =========================

        modelBuilder.Entity<Riego>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Fecha)
                .IsRequired();

            entity.Property(e => e.DuracionMinutos)
                .IsRequired();

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.HasOne(e => e.Siembra)
                .WithMany(s => s.Riegos)
                .HasForeignKey(e => e.SiembraId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.Metodo)
                .WithMany(m => m.Riegos)
                .HasForeignKey(e => e.MetodoId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // =========================
        // COSECHA
        // =========================

        modelBuilder.Entity<Cosecha>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Fecha)
                .IsRequired();

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.HasIndex(e => e.SiembraId)
                .IsUnique();

            entity.HasOne(e => e.Siembra)
                .WithOne(s => s.Cosecha)
                .HasForeignKey<Cosecha>(e => e.SiembraId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // =========================
        // UNIDAD MEDIDA
        // =========================

        modelBuilder.Entity<UnidadMedida>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Nombre)
                .IsRequired()
                .HasMaxLength(50);

            entity.Property(e => e.Abreviatura)
                .IsRequired()
                .HasMaxLength(10);
        });

        // =========================
        // PRODUCTO COSECHA
        // =========================

        modelBuilder.Entity<ProductoCosecha>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Cantidad)
                .HasColumnType("decimal(12,2)")
                .IsRequired();

            entity.Property(e => e.Descripcion)
                .HasColumnType("text");

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.HasOne(e => e.Cosecha)
                .WithMany(c => c.ProductosCosecha)
                .HasForeignKey(e => e.CosechaId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.UnidadMedida)
                .WithMany(u => u.ProductosCosecha)
                .HasForeignKey(e => e.UnidadMedidaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // =========================
        // VENTA
        // =========================

        modelBuilder.Entity<Venta>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Comprador)
                .IsRequired()
                .HasMaxLength(150);

            entity.Property(e => e.Fecha)
                .IsRequired();

            entity.Property(e => e.TotalVenta)
                .HasColumnType("decimal(12,2)")
                .IsRequired();

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.HasOne(e => e.Usuario)
                .WithMany(u => u.Ventas)
                .HasForeignKey(e => e.UsuarioId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // =========================
        // DETALLE VENTA
        // =========================

        modelBuilder.Entity<DetalleVenta>(entity =>
        {
            entity.HasKey(e => e.Id);

            entity.Property(e => e.Cantidad)
                .HasColumnType("decimal(12,2)")
                .IsRequired();

            entity.Property(e => e.PrecioUnitario)
                .HasColumnType("decimal(12,2)")
                .IsRequired();

            entity.Property(e => e.Subtotal)
                .HasColumnType("decimal(12,2)")
                .IsRequired();

            entity.Property(e => e.CreatedAt)
                .IsRequired();

            entity.HasOne(e => e.Venta)
                .WithMany(v => v.DetallesVenta)
                .HasForeignKey(e => e.VentaId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(e => e.ProductoCosecha)
                .WithMany(p => p.DetallesVenta)
                .HasForeignKey(e => e.ProductoCosechaId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // =========================
        // DATOS INICIALES
        // =========================

        modelBuilder.Entity<Rol>().HasData(
            new Rol { Id = 1, Nombre = "Administrador" },
            new Rol { Id = 2, Nombre = "Técnico Agrícola" },
            new Rol { Id = 3, Nombre = "Agricultor" }
        );

        modelBuilder.Entity<EstadoSiembra>().HasData(
            new EstadoSiembra { Id = 1, Nombre = "Activa" },
            new EstadoSiembra { Id = 2, Nombre = "Cosechada" },
            new EstadoSiembra { Id = 3, Nombre = "Cancelada" }
        );

        modelBuilder.Entity<MetodoRiego>().HasData(
            new MetodoRiego { Id = 1, Nombre = "Goteo" },
            new MetodoRiego { Id = 2, Nombre = "Aspersión" },
            new MetodoRiego { Id = 3, Nombre = "Manual" },
            new MetodoRiego { Id = 4, Nombre = "Gravedad" }
        );

        modelBuilder.Entity<UnidadMedida>().HasData(
            new UnidadMedida { Id = 1, Nombre = "Kilogramo", Abreviatura = "kg" },
            new UnidadMedida { Id = 2, Nombre = "Tonelada", Abreviatura = "t" },
            new UnidadMedida { Id = 3, Nombre = "Quintal", Abreviatura = "qq" }
        );
    }
}