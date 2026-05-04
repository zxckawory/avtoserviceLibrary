using avtoserviceLibrary.Context;
using avtoserviceLibrary.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace avtoserviceLibrary
{
    public class FuelTypeService
    {
        private readonly AvtoserviceContext avtoserviceContext = new();
        public async Task<List<FuelType>> ListFuelType()
        {
            return await avtoserviceContext.FuelTypes.ToListAsync();
        }
    }
}
