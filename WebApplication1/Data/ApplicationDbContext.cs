using Microsoft.EntityFrameworkCore;
using WebApplication1.Models;
using System;
using System.Collections.Generic;

namespace WebApplication1.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Well> Wells { get; set; }
        public DbSet<Subsidiary> Subsidiaries { get; set; }
        public DbSet<Ngdu> Ngdus { get; set; }
        public DbSet<Cdng> Cdngs { get; set; }
        public DbSet<SubsoilPlot> SubsoilPlots { get; set; }
        public DbSet<Field> Fields { get; set; }
        public DbSet<WellPad> WellPads { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

           
            modelBuilder.Entity<Well>()
                .HasIndex(w => new { w.Name, w.WellPadId })
                .IsUnique();

            modelBuilder.Entity<Ngdu>()
                .HasIndex(n => new { n.Name, n.SubsidiaryId })
                .IsUnique();

            modelBuilder.Entity<Cdng>()
                .HasIndex(c => new { c.Name, c.NgduId })
                .IsUnique();

            modelBuilder.Entity<Field>()
                .HasIndex(f => new { f.Name, f.SubsoilPlotId })
                .IsUnique();

            modelBuilder.Entity<WellPad>()
                .HasIndex(wp => new { wp.Name, wp.FieldId })
                .IsUnique();

            

            var rnd = new Random(42); 

          
            var subsidiary = new Subsidiary { Id = 1, Name = "ООО \"РН-Юганскнефтегаз\"" };
            modelBuilder.Entity<Subsidiary>().HasData(subsidiary);

          
            var ngdus = new List<Ngdu>();
            string[] ngduNames = { "Мамонтовнефть", "Приобьнефть", "Юганскнефть", "Балыкнефть", "Правдинскнефть", "Майскнефть" };
            for (int i = 1; i <= 6; i++)
            {
                ngdus.Add(new Ngdu { Id = i, Name = $"НГДУ \"{ngduNames[i - 1]}\"", SubsidiaryId = 1 });
            }
            modelBuilder.Entity<Ngdu>().HasData(ngdus);

            
            var cdngs = new List<Cdng>();
            int cdngIdCounter = 1;
            foreach (var ngdu in ngdus)
            {
                for (int c = 1; c <= 7; c++)
                {
                    cdngs.Add(new Cdng { Id = cdngIdCounter, Name = $"ЦДНГ-{c} ({ngdu.Name.Replace("НГДУ \"", "").Replace("\"", "")})", NgduId = ngdu.Id });
                    cdngIdCounter++;
                }
            }
            modelBuilder.Entity<Cdng>().HasData(cdngs);

            
            var subsoilPlots = new List<SubsoilPlot>();
            for (int i = 1; i <= 5; i++)
            {
                subsoilPlots.Add(new SubsoilPlot { Id = i, Name = $"Лицензионный участок №{i}" });
            }
            modelBuilder.Entity<SubsoilPlot>().HasData(subsoilPlots);

            
            var fields = new List<Field>();
            string[] fieldTemplates = { "Мамонтовское", "Приобское", "Усть-Балыкское", "Правдинское", "Малобалыкское", "Тепловское", "Петелинское", "Асомкинское", "Салымское", "Кузоваткинское", "Эрвье", "Чупальское", "Пойковское" };
            for (int i = 1; i <= 15; i++)
            {
                string name = i <= fieldTemplates.Length ? fieldTemplates[i - 1] : fieldTemplates[i - 10] + " (Северный купол)";
                fields.Add(new Field { Id = i, Name = $"{name} месторождение", SubsoilPlotId = rnd.Next(1, 6) });
            }
            modelBuilder.Entity<Field>().HasData(fields);

           
            var wellPads = new List<WellPad>();
            for (int i = 1; i <= 1000; i++)
            {
                wellPads.Add(new WellPad
                {
                    Id = i,
                    Name = $"Куст {100 + i}",
                    FieldId = rnd.Next(1, fields.Count + 1),
                    CdngId = rnd.Next(1, cdngs.Count + 1)
                });
            }
            modelBuilder.Entity<WellPad>().HasData(wellPads);

            var wells = new List<Well>();
            string[] types = { "нефтяная", "нагнетательная", "газовая", "водозаборная" };
            string[] statuses = { "в работе", "консервация", "ожидание КРС", "освоение" };

            
            var uniqueCheck = new HashSet<string>();

            for (int i = 1; i <= 30000; i++)
            {
                int wellPadId = rnd.Next(1, wellPads.Count + 1);
                string name = $"{rnd.Next(1000, 9999)}G";
                string key = $"{name}_{wellPadId}";

                
                while (uniqueCheck.Contains(key))
                {
                    name = $"{rnd.Next(1000, 9999)}X";
                    key = $"{name}_{wellPadId}";
                }
                uniqueCheck.Add(key);

                double flowRate = Math.Round(rnd.NextDouble() * (150.0 - 5.0) + 5.0, 1);
                double waterCut = Math.Round(rnd.NextDouble() * 95.0, 1);

                wells.Add(new Well
                {
                    Id = i,
                    Name = name,
                    FlowRate = flowRate,
                    WellType = types[rnd.Next(types.Length)],
                    Status = statuses[rnd.Next(statuses.Length)],
                    WaterCut = waterCut,
                    WellPadId = wellPadId
                });
            }
            modelBuilder.Entity<Well>().HasData(wells);
        }
    }
}