using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantApp.Data.Entities;

public class Restaurant
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string City { get; set; }
    public DateTime CreatedAt { get; set; }

    public ICollection<DiningTable> DiningTables { get; set; }
    public ICollection<Reservation> Reservations { get; set; }
}
