using Catalogo.Data;
using Catalogo.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Catalogo.Tests
{
    public static class DbContextTests
    {
        public static AppDbContext CreateInMemoryContext(string dbName)
        {
            var options = new DbContextOptionsBuilder<AppDbContext>()
                .UseInMemoryDatabase(databaseName: dbName)
                .Options;

            var context = new AppDbContext(options);

            if (!context.Categorias.Any(c => c.Nome == "Sem Categoria"))
            {
                context.Categorias.Add(new Categoria { Nome = "Sem Categoria" });
                context.SaveChanges();
            }

            return context;
        }
    }
}
