using avtoserviceLibrary.Context;
using avtoserviceLibrary.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace avtoserviceLibrary
{
    public class CarService
    {
        private readonly AvtoserviceContext avtoserviceContext = new();

        public async Task NewCar(Car car)
        {
            avtoserviceContext.Cars.Add(car);
            await avtoserviceContext.SaveChangesAsync();
        }

        public async Task DeleteCar(int id)
        {
            var car = await avtoserviceContext.Cars.Include(x => x.Orders).FirstAsync(x => x.Id == id);
            if (car == null)
            {
                return;
            }
            avtoserviceContext.Cars.Remove(car);
            await avtoserviceContext.SaveChangesAsync();
        }

        public async Task UpdateCar(Car car)
        {
            avtoserviceContext.Cars.Update(car);
            await avtoserviceContext.SaveChangesAsync();
        }

        public async Task<Car?> FindCarId(int id)
        {
            return await avtoserviceContext.Cars.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<Car>> ListCar()
        {
            return await avtoserviceContext.Cars.Include(x => x.CarType).Include(x => x.FuelType).ToListAsync();
        }
    }
}
