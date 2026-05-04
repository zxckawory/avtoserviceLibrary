using avtoserviceLibrary.Context;
using avtoserviceLibrary.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace avtoserviceLibrary
{
    public class CarTypeService
    {
        private readonly AvtoserviceContext avtoserviceContext = new();
        public async Task<List<CarType>> ListCarType()
        {
            return await avtoserviceContext.CarTypes.ToListAsync();
        }
    }
}
