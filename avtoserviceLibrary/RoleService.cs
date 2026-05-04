using avtoserviceLibrary.Context;
using avtoserviceLibrary.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace avtoserviceLibrary
{
    public class RoleService
    {
        private readonly AvtoserviceContext avtoserviceContext = new();

        public async Task NewRole(Role role)
        {
            avtoserviceContext.Roles.Add(role);
            await avtoserviceContext.SaveChangesAsync();
        }

        public async Task DeleteRole(int id)
        {
            var role = await avtoserviceContext.Users.FindAsync(id);
            if (role == null)
            {
                return;
            }
            avtoserviceContext.Users.Remove(role);
            await avtoserviceContext.SaveChangesAsync();
        }

        public async Task UpdateRole(Role role)
        {
            avtoserviceContext.Roles.Update(role);
            await avtoserviceContext.SaveChangesAsync();
        }

        public async Task<Role?> FindRoleId(int id)
        {
            return await avtoserviceContext.Roles.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<List<Role>> RoleList()
        {
            return await avtoserviceContext.Roles.ToListAsync();
        }
    }
}
