using Vazhegoon.DAL.Contexts;
using Vazhegoon.DAL.Interop.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Z.EntityFramework.Extensions;

namespace Vazhegoon.DAL.Infra
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly VazhegoonDbContext _context;
        public UnitOfWork(VazhegoonDbContext context)
        {
            _context = context;
        }
        public async Task CompleteAsync()
        {
            try
            {
                //if (_context.ChangeTracker.Entries().Where(x => x.State != Microsoft.EntityFrameworkCore.EntityState.Unchanged).Count() > 0)
                //    await _context.BulkSaveChangesAsync();
                //else
                    await _context.SaveChangesAsync();
            }
            catch(Exception err)
            {
                throw err;
            }
        }
        public void Complete()
        {
            try
            {
                if (_context.ChangeTracker.Entries().Where(x => x.State != Microsoft.EntityFrameworkCore.EntityState.Unchanged).Count() > 0)
                    _context.BulkSaveChanges();
                else
                    _context.SaveChanges();
            }
            catch (Exception err)
            {
                throw err;
            }
        }
    }
}
