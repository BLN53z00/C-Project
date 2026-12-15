using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace RPG.DATA
{
    public class RaceEntity : IDbEntity, IDbCarac
    {
        #region IDbEntity
        //[Key]
        public int Id { get; set; }

        public DateTime CreatedAt { get; set; }
        public required string CreatedBy { get; set; }

        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        #endregion
        public string Name { get; set; } = "";

        public Characteristic Caracteristics { get ; set; }
    }

    public class RaceRepository : DbRepository<RaceEntity>
    {
        public override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            Characteristic.OnModelCreating<RaceEntity>(modelBuilder);
        }

    }

}
