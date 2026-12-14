using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using System.Runtime.InteropServices.Marshalling;

namespace RPG.DATA
{
    // Rpg.Core/Caracteristiques.cs
    public struct Characteristic
    {
        public int Strength        { get; set; } = 10;
        public int Dexterity    { get; set; } = 10;
        public int Constitution { get; set; } = 10;
        public int Intelligence { get; set; } = 10;
        public int Wisdom { get; set; } = 10;
        public int Charisma     { get; set; } = 10;
        public Characteristic()
        {
        }

        // Division entière : 7 donne -2, 15 donne +2
        public static int Modificateur(int valeur) => valeur / 2 - 5;


        public static void OnModelCreating<E>(ModelBuilder modelBuilder) where E : class, IDbCarac
        {
            modelBuilder.Entity<E>(builder =>
            {
                builder.ComplexProperty(c => c.Caracteristics, caracBuilder =>
                {
                    caracBuilder.Property(a => a.Strength).HasColumnName("Carac_" + nameof(Characteristic.Strength));
                    caracBuilder.Property(a => a.Dexterity).HasColumnName("Carac_" + nameof(Characteristic.Dexterity));
                    caracBuilder.Property(a => a.Constitution).HasColumnName("Carac_" + nameof(Characteristic.Constitution));
                    caracBuilder.Property(a => a.Intelligence).HasColumnName("Carac_" + nameof(Characteristic.Intelligence));
                    caracBuilder.Property(a => a.Charisma).HasColumnName("Carac_" + nameof(Characteristic.Charisma));
                    caracBuilder.Property(a => a.Wisdom).HasColumnName("Carac_" + nameof(Characteristic.Wisdom));
                });
            });
        }
    }
}
