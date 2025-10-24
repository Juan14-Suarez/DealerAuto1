using DealerAuto1.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;

namespace DealerAuto1.Models;

public partial class ConcensionariosContext : IdentityDbContext<Usuario, IdentityRole<int>, int>
{
    public ConcensionariosContext()
    {
    }

    public ConcensionariosContext(DbContextOptions<ConcensionariosContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Cliente> Clientes { get; set; }

    public virtual DbSet<Compra> Compras { get; set; }

    public virtual DbSet<DetalleVenta> DetalleVentas { get; set; }

    public virtual DbSet<Inventario> Inventarios { get; set; }

    public virtual DbSet<Pago> Pagos { get; set; }

    public virtual DbSet<Proveedore> Proveedores { get; set; }

    public virtual DbSet<Seguro> Seguros { get; set; }

    public virtual DbSet<Usuario> Usuarios { get; set; }

    public virtual DbSet<Vehiculo> Vehiculos { get; set; }

    public virtual DbSet<Venta> Ventas { get; set; }

    public DbSet<Factura> Factura { get; set; }

    //   protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    //#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
    //        => optionsBuilder.UseSqlServer("Server=DESKTOP-UNBRV4D;Database=CONCENSIONARIOS;Trusted_Connection=True;TrustServerCertificate=True");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Cliente>(entity =>
        {
            entity.HasKey(e => e.IdCliente).HasName("PK__Clientes__E005FBFF86F93C80");

            entity.Property(e => e.IdCliente).HasColumnName("ID_Cliente");
            entity.Property(e => e.Apellido)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Cedula)
                .HasMaxLength(15)
                .IsUnicode(false);
            entity.Property(e => e.Direccion)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("Fecha_Registro");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Telefono)
                .HasMaxLength(12)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Compra>(entity =>
        {
            entity.HasKey(e => e.IdCompra).HasName("PK__Compras__A9D5994E94A6FC6C");

            entity.Property(e => e.IdCompra).HasColumnName("ID_Compra");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("Fecha_Registro");
            entity.Property(e => e.IdProveedor).HasColumnName("ID_Proveedor");
            entity.Property(e => e.UsuarioId).HasColumnName("ID_Usuario");
            entity.Property(e => e.Total).HasColumnType("money");

            entity.HasOne(d => d.IdProveedorNavigation).WithMany(p => p.Compras)
                .HasForeignKey(d => d.IdProveedor)
                .HasConstraintName("FK__Compras__ID_Prov__05D8E0BE");

            entity.HasOne(d => d.Usuario)
            .WithMany(p => p.Compras)
            .HasForeignKey(d => d.UsuarioId)
            .HasConstraintName("FK_Compras_Usuario");
        });

        modelBuilder.Entity<DetalleVenta>(entity =>
        {
            entity.HasKey(e => e.IdDetalleVenta).HasName("PK__DetalleV__0157010A0BF77C5A");

            entity.Property(e => e.IdDetalleVenta).HasColumnName("ID_DetalleVenta");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("Fecha_Registro");
            entity.Property(e => e.IdVehiculo).HasColumnName("ID_Vehiculo");
            entity.Property(e => e.IdVenta).HasColumnName("ID_Venta");
            entity.Property(e => e.PrecioUnitario)
                .HasColumnType("money")
                .HasColumnName("Precio_Unitario");
            entity.Property(e => e.Subtotal)
                .HasComputedColumnSql("([Precio_Unitario]*[Cantidad])", true)
                .HasColumnType("money");

            entity.HasOne(d => d.IdVehiculoNavigation).WithMany(p => p.DetalleVenta)
                .HasForeignKey(d => d.IdVehiculo)
                .HasConstraintName("FK__DetalleVe__ID_Ve__0B91BA14");

            entity.HasOne(d => d.IdVentaNavigation).WithMany(p => p.DetalleVenta)
                .HasForeignKey(d => d.IdVenta)
                .HasConstraintName("FK__DetalleVe__ID_Ve__0A9D95DB");
        });

        modelBuilder.Entity<Inventario>(entity =>
        {
            entity.HasKey(e => e.IdInventario).HasName("PK__Inventar__4FF101516FEE35F7");

            entity.ToTable("Inventario");

            entity.Property(e => e.IdInventario).HasColumnName("ID_Inventario");
            entity.Property(e => e.CantidadDisponible).HasColumnName("Cantidad_Disponible");
            entity.Property(e => e.FechaIngreso).HasColumnName("Fecha_Ingreso");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("Fecha_Registro");
            entity.Property(e => e.IdVehiculo).HasColumnName("ID_Vehiculo");
            entity.Property(e => e.UbicacionLote)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("Ubicacion_Lote");

            entity.HasOne(d => d.IdVehiculoNavigation).WithMany(p => p.Inventarios)
                .HasForeignKey(d => d.IdVehiculo)
                .HasConstraintName("FK__Inventari__ID_Ve__7A672E12");
        });

        modelBuilder.Entity<Pago>(entity =>
        {
            entity.HasKey(e => e.IdPago).HasName("PK__Pagos__AE88B42925D09ED1");

            entity.Property(e => e.IdPago).HasColumnName("ID_Pago");
            entity.Property(e => e.FechaPago).HasColumnName("Fecha_Pago");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("Fecha_Registro");
            entity.Property(e => e.IdVenta).HasColumnName("ID_Venta");
            entity.Property(e => e.MetodoPago)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Metodo_Pago");
            entity.Property(e => e.Monto).HasColumnType("money");

            entity.HasOne(d => d.IdVentaNavigation).WithMany(p => p.Pagos)
                .HasForeignKey(d => d.IdVenta)
                .HasConstraintName("FK__Pagos__ID_Venta__7E37BEF6");
        });

        modelBuilder.Entity<Proveedore>(entity =>
        {
            entity.HasKey(e => e.IdProveedor).HasName("PK__Proveedo__7D65272F3AA66E89");

            entity.Property(e => e.IdProveedor).HasColumnName("ID_Proveedor");
            entity.Property(e => e.Direccion)
                .HasMaxLength(200)
                .IsUnicode(false);
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("Fecha_Registro");
            entity.Property(e => e.Nombre)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Telefono)
                .HasMaxLength(12)
                .IsUnicode(false);
        });

        modelBuilder.Entity<Seguro>(entity =>
        {
            entity.HasKey(e => e.IdSeguro).HasName("PK__Seguros__8F2832ACC5570D13");

            entity.Property(e => e.IdSeguro).HasColumnName("ID_Seguro");
            entity.Property(e => e.Aseguradora)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.Costo).HasColumnType("money");
            entity.Property(e => e.FechaFin).HasColumnName("Fecha_Fin");
            entity.Property(e => e.FechaInicio).HasColumnName("Fecha_Inicio");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("Fecha_Registro");
            entity.Property(e => e.IdVehiculo).HasColumnName("ID_Vehiculo");

            entity.HasOne(d => d.IdVehiculoNavigation).WithMany(p => p.Seguros)
                .HasForeignKey(d => d.IdVehiculo)
                .HasConstraintName("FK__Seguros__ID_Vehi__02084FDA");
        });

        modelBuilder.Entity<Usuario>(entity =>
        {
            entity.ToTable("Usuario"); // puedes dejarlo así si quieres renombrar AspNetUsers → Usuario
                                       // o quitarlo si prefieres mantener AspNetUsers

            entity.Property(e => e.NombreCompleto)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.Property(e => e.Documento)
                .HasMaxLength(100)
                .IsUnicode(false);

            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("Fecha_Registro");

            entity.Property(e => e.Estado)
                .HasDefaultValue(true);
        });

        modelBuilder.Entity<Vehiculo>(entity =>
        {
            entity.HasKey(e => e.IdVehiculo).HasName("PK__Vehiculo__FEFD7E33440771EB");

            entity.HasIndex(e => e.Vin, "UQ__Vehiculo__C5DF234C81D804F3").IsUnique();

            entity.Property(e => e.IdVehiculo).HasColumnName("ID_Vehiculo");
            entity.Property(e => e.Color)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Condicion)
                .HasMaxLength(20)
                .IsUnicode(false);
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("Fecha_Registro");
            entity.Property(e => e.IdProveedor).HasColumnName("ID_Proveedor");
            entity.Property(e => e.Marca)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Modelo)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Precio).HasColumnType("money");
            entity.Property(e => e.Tipo)
                .HasMaxLength(30)
                .IsUnicode(false);
            entity.Property(e => e.Vin)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("VIN");

            entity.HasOne(d => d.IdProveedorNavigation).WithMany(p => p.Vehiculos)
                .HasForeignKey(d => d.IdProveedor)
                .HasConstraintName("FK__Vehiculos__ID_Pr__59FA5E80");
        });

        modelBuilder.Entity<Venta>(entity =>
        {
            entity.HasKey(e => e.IdVenta).HasName("PK__Ventas__3CD842E51004540A");

            entity.Property(e => e.IdVenta).HasColumnName("ID_Venta");
            entity.Property(e => e.FechaRegistro)
                .HasDefaultValueSql("(getdate())")
                .HasColumnName("Fecha_Registro");
            entity.Property(e => e.FormaPago)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasColumnName("Forma_Pago");
            entity.Property(e => e.IdCliente).HasColumnName("ID_Cliente");
            entity.Property(e => e.UsuarioId).HasColumnName("ID_Usuario");
            entity.Property(e => e.IdVehiculo).HasColumnName("ID_Vehiculo");
            entity.Property(e => e.PrecioVenta)
                .HasColumnType("money")
                .HasColumnName("Precio_Venta");

            entity.HasOne(d => d.IdClienteNavigation).WithMany(p => p.Venta)
                .HasForeignKey(d => d.IdCliente)
                .HasConstraintName("FK__Ventas__ID_Clien__74AE54BC");

            entity.HasOne(d => d.Usuario)
            .WithMany(p => p.Venta)
            .HasForeignKey(d => d.UsuarioId)
            .HasConstraintName("FK_Ventas_Usuario");

            entity.HasOne(d => d.IdVehiculoNavigation).WithMany(p => p.Venta)
                .HasForeignKey(d => d.IdVehiculo)
                .HasConstraintName("FK__Ventas__ID_Vehic__76969D2E");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
