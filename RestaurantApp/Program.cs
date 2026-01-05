
using Microsoft.EntityFrameworkCore;
using RestaurantApp.Data.Context;
using RestaurantApp.Data.Entities;
using RestaurantApp.Dtos;
using RestaurantApp.Validation;
using System.Net;

Console.WriteLine("RestauranApp");

AppDbContext _context=new AppDbContext();

var restaurantValidator = new CreateRestaurantValidator();
var diningTableValidator = new CreateDiningTableValidator();
var reservationValidator = new CreateReservationValidator();

bool exit = false;

while (!exit)
{
    Console.WriteLine("\n=== Restaurant App ===");
    Console.WriteLine("1. Add Restaurant");
    Console.WriteLine("2. List Restaurants");
    Console.WriteLine("3. Delete Restaurant");
    Console.WriteLine("4. Add DiningTable to Restaurant");
    Console.WriteLine("5. List DiningTables by Restaurant");
    Console.WriteLine("6. Create Reservation");
    Console.WriteLine("7. List Reservations by Restaurant");
    Console.WriteLine("8. Update Reservation");
    Console.WriteLine("9. Cancel Reservation");
    Console.WriteLine("0. Exit");
    Console.Write("Your choice: ");
    var choice = Console.ReadLine();

    switch (choice)
    {
        case "1":
            AddRestaurant();
            break;
        case "2":
            ListRestaurants();
            break;
        case "3":
            DeleteRestaurant();
            break;
        case "4":
            AddDiningTable();
            break;
        case "5":
            ListDiningTablesByRestaurant();
            break;
        case "6":
            CreateReservation();
            break;
        case "7":
            ListReservationsByRestaurant();
            break;
        case "8":
            UpdateReservation();
            break;
        case "9":
            CancelReservation();
            break;

        case "0":
            exit= true;
            break;
        default:
            Console.WriteLine("Wrong choice!");
            break;
    }

}

void AddRestaurant()
{
    Console.WriteLine("Name:  ");
    var name=Console.ReadLine();
    Console.WriteLine("City:  ");
    var city = Console.ReadLine();

    var request = new CreateRestaurantRequest { Name = name, City = city };
    var result = restaurantValidator.Validate(request);

    if (!result.IsValid)
    {
        Console.WriteLine("Validation error: ");
        foreach (var error in result.Errors)
            Console.WriteLine($"- {error.ErrorMessage}");
        return;
    }

    var restaurant = new Restaurant { Name=request.Name, City=request.City};
    _context.Restaurants.Add(restaurant);
    _context.SaveChanges();
    Console.WriteLine($"Restaurant '{restaurant.Name}' is added successfully");

}

void ListRestaurants()
{
    var restaurants = _context.Restaurants.ToList();
    Console.WriteLine("\n --- Restaurants ---");
    foreach( var restaurant in restaurants )
        Console.WriteLine($"{restaurant.Id}. {restaurant.Name}");

}

void DeleteRestaurant()
{ 
    ListRestaurants();
    Console.WriteLine("Write down restaurant's Id you want to delete");
    if (!int.TryParse(Console.ReadLine(), out int id))
        return;

    var restaurant = _context.Restaurants
        .Include(r=>r.DiningTables)
        .Include(r=>r.Reservations)
        .SingleOrDefault(r=>r.Id== id);

    if (restaurant == null)
    {
        Console.WriteLine("Restaurant is not found!");
        return;
    }

    _context.Restaurants.Remove(restaurant);
    _context.SaveChanges();
    Console.WriteLine("Restaurant removed successfully!");

}



void AddDiningTable()
{ 
    ListRestaurants();

    Console.WriteLine("Restaurant Id");
    if (!int.TryParse(Console.ReadLine(), out int restaurantid))
        return;
    var restaurant = _context.Restaurants.Find(restaurantid);
    if (restaurant == null)
    {
        Console.WriteLine("Restaurant is not found");
        return;
    }

    Console.WriteLine("Dining Table number: ");
    if (!int.TryParse(Console.ReadLine(), out int tableNumber))
        return;
    Console.WriteLine("Capacity: ");
    if(!int.TryParse(Console.ReadLine(),out int capacity))
        return;

    var request = new CreateDiningTableRequest
    {
        DiningTableNumber = tableNumber,
        Capacity = capacity,
        RestaurantId = restaurantid
    };

    var result = diningTableValidator.Validate(request);
    if (!result.IsValid)
    {
        Console.WriteLine("Validation error: ");
        foreach (var error in result.Errors)
        {
            Console.WriteLine($"- {error.ErrorMessage}");
            return;
        }
    }

    var diningTable = new DiningTable
    {
        DiningTableNumber = request.DiningTableNumber,
        Capacity = request.Capacity,
        RestaurantId = request.RestaurantId,
        IsActive = true
    };

    _context.DiningTables.Add(diningTable);
    _context.SaveChanges();
    Console.WriteLine("Dining Table is added successfully!");

}

void ListDiningTablesByRestaurant()
{ 
    ListRestaurants();
    Console.Write("Restaurant Id: ");
    if (!int.TryParse(Console.ReadLine(), out int restaurantId))
    return;

    var tables = _context.DiningTables
        .Where(d=>d.RestaurantId==restaurantId)
        .ToList();

    Console.WriteLine($"\n ---DiningTables for Restaurant {restaurantId}---");
    foreach (var table in tables)
    {
        Console.WriteLine($"Table {table.DiningTableNumber}, Capacity {table.Capacity}, Active {table.IsActive}");
    }
}

void CreateReservation()
{
    ListRestaurants();
    Console.WriteLine("Restaurant Id: ");
    if (!int.TryParse(Console.ReadLine(), out int restaurantId))
        return;

    var tables =_context.DiningTables
        .Where (d=>d.RestaurantId== restaurantId)
        .ToList();

    Console.WriteLine("Available Tables: ");
    foreach (var table in tables)
    {
        Console.WriteLine($"Table {table.Id}: Number {table.DiningTableNumber}, Capacity {table.Capacity}");
    }

    Console.Write("DiningTable Id: ");
    if (!int.TryParse(Console.ReadLine(), out int tableId)) 
        return;
    Console.Write("Customer Name: ");
    var customerName=Console.ReadLine();

    Console.Write("Guest Count: ");
    if (!int.TryParse(Console.ReadLine(), out int guestCount))
        return;

    Console.Write("Reservation Date (yyy-MM-dd HH:mm): ");
    if (!DateTime.TryParse(Console.ReadLine(), out DateTime reservationDate))
        return;

    var request = new CreateReservationRequest
    {
        CustomerName = customerName,
        ReservationDate = reservationDate,
        GuestCount = guestCount,
        RestaurantId = restaurantId,
        DiningTableId = tableId
    };

    var result = reservationValidator.Validate(request);
    if (!result.IsValid)
    {
        Console.WriteLine("Validation error: ");
        foreach ( var error in result.Errors)
            Console.WriteLine($"- {error.ErrorMessage}");
        return;
    }

    var reservation = new Reservation
    {
        CustomerName = request.CustomerName,
        ReservationDate = request.ReservationDate,
        GuestCount = request.GuestCount,
        RestaurantId = request.RestaurantId,
        DiningTableId = request.DiningTableId
    };

    _context.Reservations.Add(reservation);
    _context.SaveChanges();
    Console.WriteLine("Reservation added successfully!");
}

void ListReservationsByRestaurant()
{
    ListRestaurants();
    Console.WriteLine("Restaurant Id: ");
    if (!int.TryParse(Console.ReadLine(), out int restaurantId))
        return;

    var reservations =_context.Reservations
        .Where(r=>r.RestaurantId== restaurantId)
        .Include(r => r.DiningTable)
        .ToList();

    Console.WriteLine($"\n -- Reservations for Restaurant {restaurantId} ---");
    foreach ( var reservation in reservations)
        Console.WriteLine($"Reservation {reservation.Id}: {reservation.CustomerName}, Guests {reservation.GuestCount}");

}

void UpdateReservation()
{ 
    ListReservationsByRestaurant();
    Console.Write("Reservation Id:");
    if (!int.TryParse(Console.ReadLine(), out int reservationId))
        return;

    var reservation = _context.Reservations.Find(reservationId);
    if (reservation == null)
    { 
        Console.WriteLine("Reservation is not found"); 
        return;
    }

    Console.Write("Customer Name: ");
    var customerName = Console.ReadLine();

    Console.Write("New Guest Count: ");
    if (!int.TryParse(Console.ReadLine(), out int guestCount))
        return;

    Console.Write("New Reservation Date (yyyy-MM-dd HH:mm): ");
    if (!DateTime.TryParse(Console.ReadLine(), out DateTime reservationDate)) 
        return;

    reservation.GuestCount= guestCount;
    reservation.ReservationDate= reservationDate;
    reservation.CustomerName = customerName;

    var request = new CreateReservationRequest
    {
        GuestCount = guestCount,
        ReservationDate = reservationDate,
        CustomerName=customerName
    };

    var result = reservationValidator.Validate(request);
    if (!result.IsValid)
    {
        Console.WriteLine("Validation error: ");
        foreach (var error in result.Errors)
            Console.WriteLine($"- {error.ErrorMessage}");
        return;
    }

    _context.SaveChanges();
    Console.WriteLine("Reservation has updated");
}

void CancelReservation()
{
    ListReservationsByRestaurant();
    Console.Write("Reservation Id: ");
    if (!int.TryParse(Console.ReadLine(), out int reservationId))
        return;

    var reservation =_context.Reservations.Find(reservationId);
    if (reservation == null)
    {
        Console.WriteLine("Reservation has not found");
        return;
    }

    _context.Reservations.Remove(reservation);
    _context.SaveChanges();
    Console.WriteLine("Reservation has cancelled successfully!");
}