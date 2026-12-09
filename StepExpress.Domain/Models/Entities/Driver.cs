using System;
using System.Collections.Generic;
using System.Text;

namespace StepExpress.Domain.Models.Entities
{
    public  class Driver
    {
       public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
       public string Email { get; set; }
     
        public ICollection<Route> Routes { get; set; }




    }
}
