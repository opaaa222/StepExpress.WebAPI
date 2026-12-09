using StepExpress.Domain.Models.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Domain.InterFaces
{
    
    
        public interface IDriverRepository
        {
            Task<List<Driver>> GetAllDriversAsync();
            Task<Driver> GetDriverByIdAsync(int id);
            Task CreateDriverAsync(Driver driver);
            void UpdateDriver(Driver driver);
            void DeleteDriver(Driver driver);

        }

    
}
