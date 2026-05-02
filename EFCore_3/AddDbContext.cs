using EFCore_3.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EFCore_3
{
    internal class AddDbContext:DbContext
    {
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(@"Server=.\SQL2026;Database=MyAssinmentEFC3;Trusted_Connection=True;TrustServerCertificate=True");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
           #region OneToOneMandatory
           modelBuilder.Entity<Organizer>()
               .HasOne(O => O.Profiles)
               .WithOne(P => P.Organizers)
               .HasForeignKey<Profile>(P => P.ProfileId);
            #endregion

            #region OneToOneOptionalTotal
            modelBuilder.Entity<Attendee>()
                .HasOne(A => A.Badges)
                .WithOne(B => B.Attendees)
                .HasForeignKey<Badge>(B => B.AttendeeBadge);
            #endregion
            #region ManyToMany
            modelBuilder.Entity<EventAttendee>(EA =>
            {
                EA.HasKey(r => new { r.AttendeeId, r.EventId });

                EA.HasOne(r => r.Attendee)
                      .WithMany(a => a.EventAttendees)
                      .HasForeignKey(r => r.AttendeeId);

                EA.HasOne(r => r.Event)
                      .WithMany(e => e.EventAttendees)
                      .HasForeignKey(r => r.EventId);
            });
            #endregion
            #region SelfRelation
            modelBuilder.Entity<Event>()
                .HasOne(E => E.Sessions)
                .WithMany()
                .HasForeignKey(E => E.SessionId);
            #endregion
        }

        public DbSet<Profile> Profiles { get; set; }
        public DbSet<Organizer> Organizers { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Badge> Badges { get; set; }
        public DbSet<Attendee> Attendees { get; set; }




    }

}
