using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace RPG.DATA
{
    public class JobEntity : IDbEntity
    {
        public int Id { get; set; }
        public DateTime CreatedAt { get; set; }
        public string CreatedBy { get; set; } = "";
        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        public string Name { get; set; } = "";
    }

    public class JobRepository : DbRepository<JobEntity>
    {
        public override void OnModelCreating(ModelBuilder modelbuilder) 
        {
            base.OnModelCreating(modelbuilder);
            var entity = modelbuilder.Entity<JobEntity>();

            entity.Property(e => e.Name).IsRequired(true).HasMaxLength(30);
            //[Required, MaxLength(30)] sur Name
            entity.HasIndex(e => e.Name).IsUnique(true);
            //[Index(nameof(Name), IsUnique = true)] placé sur la classe JobEntity
        }
    }
}
