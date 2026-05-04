using avtoserviceLibrary.Context;
using avtoserviceLibrary.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace avtoserviceLibrary
{
    public class UserService
    {
        private readonly AvtoserviceContext avtoserviceContext = new();

        public async Task NewUser(User user)
        {
            avtoserviceContext.Users.Add(user);
            await avtoserviceContext.SaveChangesAsync();
        }

        public async Task DeleteUser(int id)
        {
            var user = await avtoserviceContext.Users.Include(x => x.Cars).FirstAsync(x => x.Id == id);
            if (user == null)
            {
                return;
            }
            avtoserviceContext.Users.Remove(user);
            await avtoserviceContext.SaveChangesAsync();
        }

        public async Task UpdateUser(User user)
        {
            avtoserviceContext.Users.Update(user);
            await avtoserviceContext.SaveChangesAsync();
        }

        public async Task<User?> FindUserId(int id)
        {
            return await avtoserviceContext.Users.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<User>> UserList()
        {
            return await avtoserviceContext.Users.ToListAsync();
        }
    }
}
