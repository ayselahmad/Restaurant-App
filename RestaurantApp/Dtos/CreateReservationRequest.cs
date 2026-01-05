using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantApp.Dtos;

public class CreateReservationRequest
{
    public string CustomerName { get; set; }
    public int GuestCount { get; set; }
    public DateTime ReservationDate { get; set; }
    public int RestaurantId { get; set; }
    public int DiningTableId { get; set; }
}
