using StepExpress.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Domain.InterFaces
{
    public  interface IUnitOfWork
    {
        Task SaveChangesAsync();



    }
}
