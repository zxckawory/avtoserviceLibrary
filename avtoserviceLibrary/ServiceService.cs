using avtoserviceLibrary.Context;
using avtoserviceLibrary.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace avtoserviceLibrary
{
    public class ServiceService
    {
        private readonly AvtoserviceContext avtoserviceContext = new();

        public async Task NewService(Service service)
        {
            avtoserviceContext.Services.Add(service);
            await avtoserviceContext.SaveChangesAsync();
        }

        public async Task DeleteService(int id)
        {
            var service = await avtoserviceContext.Services.FindAsync(id);
            if (service == null)
            {
                return;
            }
            avtoserviceContext.Services.Remove(service);
            await avtoserviceContext.SaveChangesAsync();
        }

        public async Task UpdateService(Service service)
        {
            avtoserviceContext.Services.Update(service);
            await avtoserviceContext.SaveChangesAsync();
        }

        public async Task<Service?> FindServiceId(int id)
        {
            return await avtoserviceContext.Services.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<Service>> ListService()
        {
            return await avtoserviceContext.Services.ToListAsync();
        }
    }
}
