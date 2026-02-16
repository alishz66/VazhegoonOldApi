using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;

namespace Vazhegoon.DAL.Interop.Interfaces
{
    public interface IUnitOfWork
    {
        Task CompleteAsync();
        void Complete();
    }
}
