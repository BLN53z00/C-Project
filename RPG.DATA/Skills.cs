using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace RPG.DATA
{
    public struct Skills
    {
        public int Acrobatics { get; set; }
        public int Athletics { get; set; }
        public int SleightOfHand { get; set; }
        public static void OnModelCreating<E>(ModelBuilder modelBuilder) where E : class, IDbSkills
        {
            modelBuilder.Entity<E>(builder =>
            {
                builder.ComplexProperty(c => c.Skills, skillsBuilder =>
                {
                    skillsBuilder.Property(a => a.Acrobatics).HasColumnName("Skills_" + nameof(Skills.Acrobatics));
                    skillsBuilder.Property(a => a.Athletics).HasColumnName("Skills_" + nameof(Skills.Athletics));
                    skillsBuilder.Property(a => a.SleightOfHand).HasColumnName("Skills_" + nameof(Skills.SleightOfHand));
                });
            });
        }
    }

    public interface IDbSkills
    {
        Skills Skills { get; set; }
    }
}
