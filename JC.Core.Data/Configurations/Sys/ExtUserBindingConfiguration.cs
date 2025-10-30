using JC.Core.Data.Entity;
using JC.Core.Data.Entity.Sys;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace JC.Core.Data.Configurations.Sys
{
    public class ExtUserBindingConfiguration: IEntityTypeConfiguration<ExtUserBindingEntity>
    {
        public void Configure(EntityTypeBuilder<ExtUserBindingEntity> b)
        {
            b.ToTable("ext_user_binding");

            b.HasKey(x => x.Id);

            b.Property(x => x.Id)
                .HasColumnName("id")
                .HasMaxLength(32)
                .IsRequired();

            b.Property(x => x.Provider)
                .HasColumnName("provider")
                .HasMaxLength(50)
                .IsRequired();

            b.Property(x => x.Subject)
                .HasColumnName("subject")
                .HasMaxLength(255)
                .IsRequired();

            b.Property(x => x.Username)
                .HasColumnName("username")
                .HasMaxLength(100);

            b.Property(x => x.Email)
                .HasColumnName("email")
                .HasMaxLength(255);

            b.Property(x => x.LocalUserId)
                .HasColumnName("local_user_id")
                .HasMaxLength(64)
                .IsRequired();

            b.Property(x => x.CreatedAt)
                .HasColumnName("created_at")
                .HasDefaultValueSql("CURRENT_TIMESTAMP")   // 对应你的 DDL
                .ValueGeneratedOnAdd()
                .IsRequired();

            b.Property(x => x.LastLoginAt)
                .HasColumnName("last_login_at");

            b.HasIndex(x => new { x.Provider, x.Subject })
                .HasDatabaseName("uq_provider_subject")
                .IsUnique();

            b.HasIndex(x => x.LocalUserId)
                .HasDatabaseName("ix_local_user");
        }
    }
}
