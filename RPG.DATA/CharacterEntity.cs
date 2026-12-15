using Microsoft.EntityFrameworkCore;
//using System.ComponentModel.DataAnnotations;
//using System.ComponentModel.DataAnnotations.Schema;

namespace RPG.DATA
{
    //[Table("T_PERSONNAGE")]
    public class CharacterEntity : IDbEntity, IDbCarac
    {
        #region IDbEntity
        //[Key]
        public int Id { get; set; }

        public DateTime CreatedAt { get; set; }
        public required string CreatedBy { get; set; } 

        public DateTime? UpdatedAt { get; set; }
        public string? UpdatedBy { get; set; }
        #endregion

        //[Required, MaxLength(30)]
        public string Name { get; set; } = "";
        public int Level { get; set; } = 1;
        public int HpMax { get; set; }
        public int HpActual { get; set; }
        public int Energy { get; set; }

        public Characteristic Caracteristics { get; set; } = Characteristic.All(10);
    }


    public class CharacterRepository : DbRepository<CharacterEntity>
    {
        public override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            Characteristic.OnModelCreating<CharacterEntity>(modelBuilder);
        }

    }
}
