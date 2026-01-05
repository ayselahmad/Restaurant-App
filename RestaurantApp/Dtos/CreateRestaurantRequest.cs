using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantApp.Dtos;

public class CreateRestaurantRequest
{
    public string Name { get; set; }
    public string City { get; set; }
}
