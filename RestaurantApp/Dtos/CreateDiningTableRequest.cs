using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantApp.Dtos
{
    public class CreateDiningTableRequest
    {
        public int DiningTableNumber { get; set; }
        public int Capacity { get; set; }
        public int RestaurantId { get; set; }
    }
}
