using avtoserviceLibrary.Context;
using avtoserviceLibrary.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace avtoserviceLibrary
{
    public class OrderService
    {
        private readonly AvtoserviceContext avtoserviceContext = new();

        public async Task NewOrder(Order order)
        {
            var serviceIds = order.Services.Select(x => x.Id).ToList();

            order.Services.Clear();

            foreach (var id in serviceIds)
            {
                var service = await avtoserviceContext.Services.FindAsync(id);
                if (service != null)
                {
                    order.Services.Add(service);
                }
            }

            avtoserviceContext.Orders.Add(order);
            await avtoserviceContext.SaveChangesAsync();
        }

        public async Task DeleteOrder(int id)
        {
            var order = await avtoserviceContext.Orders.Include(x => x.Services).FirstAsync(X => X.Id == id);
            if(order == null)
            {
                return;
            }
            order.Services.Clear();
            avtoserviceContext.Orders.Remove(order);
            await avtoserviceContext.SaveChangesAsync();
        }

        public async Task UpdateOrder(Order order)
        {
            var existingOrder = await avtoserviceContext.Orders.Include(x => x.Services).FirstOrDefaultAsync(x => x.Id == order.Id);

            if (existingOrder == null)
                return;

            existingOrder.Description = order.Description;
            existingOrder.CarId = order.CarId;


            var newServiceIds = order.Services.Select(s => s.Id).ToList();

            var toRemove = existingOrder.Services.Where(s => !newServiceIds.Contains(s.Id)).ToList();

            foreach (var s in toRemove)
            {
                existingOrder.Services.Remove(s);
            }

            
            foreach (var serviceId in newServiceIds)
            {
                if (!existingOrder.Services.Any(s => s.Id == serviceId))
                {
                    var service = await avtoserviceContext.Services.FindAsync(serviceId);
                    if (service != null)
                        existingOrder.Services.Add(service);
                }
            }

            await avtoserviceContext.SaveChangesAsync();
        }

        public async Task<Order?> FindOrderId(int id)
        {
            return await avtoserviceContext.Orders.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<Order>> ListOrder()
        {
            return await avtoserviceContext.Orders.Include(x => x.Car).ThenInclude(x => x.User).Include(x => x.Services).ToListAsync();
        }
    }
}
