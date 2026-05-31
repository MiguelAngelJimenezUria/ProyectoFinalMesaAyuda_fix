using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using ProyectoFinalMesaAyuda.Infrastructure;

namespace ProyectoFinalMesaAyuda.Infrastructure.Data;

public partial class ProyectoFinalEmpresarialesDbContext : DbContext
{
    public ProyectoFinalEmpresarialesDbContext(DbContextOptions<ProyectoFinalEmpresarialesDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<seguimiento> seguimientos { get; set; }

    public virtual DbSet<ticket> tickets { get; set; }

    public virtual DbSet<usuario> usuarios { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<seguimiento>(entity =>
        {
            entity.HasKey(e => e.seguimiento_id).HasName("seguimientos_pkey");

            entity.HasIndex(e => e.ticket_id, "idx_seguimiento_ticket");

            entity.Property(e => e.fecha_creacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone");

            entity.HasOne(d => d.ticket).WithMany(p => p.seguimientos)
                .HasForeignKey(d => d.ticket_id)
                .HasConstraintName("fk_seguimiento_ticket");

            entity.HasOne(d => d.usuario).WithMany(p => p.seguimientos)
                .HasForeignKey(d => d.usuario_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_seguimiento_usuario");
        });

        modelBuilder.Entity<ticket>(entity =>
        {
            entity.HasKey(e => e.ticket_id).HasName("tickets_pkey");

            entity.HasIndex(e => e.cliente_id, "idx_ticket_cliente");

            entity.HasIndex(e => e.estado, "idx_ticket_estado");

            entity.HasIndex(e => e.tecnico_id, "idx_ticket_tecnico");

            entity.Property(e => e.estado)
                .HasMaxLength(20)
                .HasDefaultValueSql("'Abierto'::character varying");
            entity.Property(e => e.fecha_actualizacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.fecha_cierre).HasColumnType("timestamp without time zone");
            entity.Property(e => e.fecha_creacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.prioridad)
                .HasMaxLength(20)
                .HasDefaultValueSql("'Media'::character varying");
            entity.Property(e => e.titulo).HasMaxLength(200);

            entity.HasOne(d => d.cliente).WithMany(p => p.ticketclientes)
                .HasForeignKey(d => d.cliente_id)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("fk_ticket_cliente");

            entity.HasOne(d => d.tecnico).WithMany(p => p.tickettecnicos)
                .HasForeignKey(d => d.tecnico_id)
                .HasConstraintName("fk_ticket_tecnico");
        });

        modelBuilder.Entity<usuario>(entity =>
        {
            entity.HasKey(e => e.usuario_id).HasName("usuarios_pkey");

            entity.HasIndex(e => e.correo, "usuarios_correo_key").IsUnique();

            entity.Property(e => e.activo).HasDefaultValue(true);
            entity.Property(e => e.apellido).HasMaxLength(100);
            entity.Property(e => e.correo).HasMaxLength(150);
            entity.Property(e => e.fecha_creacion)
                .HasDefaultValueSql("CURRENT_TIMESTAMP")
                .HasColumnType("timestamp without time zone");
            entity.Property(e => e.nombre).HasMaxLength(100);
            entity.Property(e => e.password_hash).HasMaxLength(255);
            entity.Property(e => e.rol).HasMaxLength(20);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
