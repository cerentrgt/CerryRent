using System;
using DataAccess.Concrete.EntityFramework;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;

namespace ConsoleUI
{
    class Program
    {
        static void Main(string[] args)
        {
            var options = new DbContextOptionsBuilder<OtoKiralamaContext>()
                .UseSqlServer(@"Server=(localdb)\mssqllocaldb;Database=CerryRent;Trusted_Connection=true")
                .Options;
            var carDal = new EfCarDal(new PooledDbContextFactory<OtoKiralamaContext>(options));

            foreach (var car in carDal.GetCarDetials())
            {
                Console.WriteLine($"{car.BrandName} {car.ModelName} / {car.ColorName}");
            }
        }
    }
}
