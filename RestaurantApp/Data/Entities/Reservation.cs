using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantApp.Data.Entities;

public class Reservation
{
    public int Id { get; set; }
    public string CustomerName { get; set; }
    public int GuestCount { get; set; }
    public DateTime ReservationDate { get; set; }
    public DateTime CreatedAt { get; set; }

    public int RestaurantId { get; set; }
    public Restaurant Restaurant { get; set; }

    public int DiningTableId { get; set; }
    public DiningTable DiningTable { get; set; }

}
