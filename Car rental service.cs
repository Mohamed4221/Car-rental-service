
using System;

public class Car
{
    public string Brand { get; }
    public string Model { get; }
    public string CarType { get; }
    public double DailyPrice { get; }

    public Car(string brand, string model, string carType, double dailyPrice)
    {
        Brand = brand;
        Model = model;
        CarType = carType;
        DailyPrice = dailyPrice;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Car: {Brand} {Model}");
        Console.WriteLine($"Type: {CarType}");
        Console.WriteLine($"Daily price: {DailyPrice:F2} PLN");
    }
}


public class Customer
{
    public string Name { get; }
    public string Email { get; }
    public string Phone { get; }

    public Customer(string name, string email, string phone)
    {
        Name = name;
        Email = email;
        Phone = phone;
    }

    public void DisplayInfo()
    {
        Console.WriteLine($"Customer: {Name}");
        Console.WriteLine($"Email: {Email}");
        Console.WriteLine($"Phone: {Phone}");
    }
}


public class Rental
{
    public Car Car { get; }
    public Customer Customer { get; }
    public int Days { get; }

    public Rental(Car car, Customer customer, int days)
    {
        Car = car;
        Customer = customer;
        Days = days;
    }

    public double CalculateCost()
    {
        return Car.DailyPrice * Days;
    }

    public void DisplayRental()
    {
        Console.WriteLine("Rental information:");
        Customer.DisplayInfo();

        Console.WriteLine("---");

        Car.DisplayInfo();
        Console.WriteLine($"Rental duration: {Days} days");
        Console.WriteLine($"Total cost: {CalculateCost():F2} PLN");
    }
}


class Program
{
    static void Main()
    {
        // Create cars
        Car car1 = new Car("Toyota", "Corolla", "Economy", 100.0);
        Car car2 = new Car("BMW", "X5", "SUV", 250.0);
        Car car3 = new Car("Mercedes", "C-Class", "Luxury", 300.0);

        // Create customers
        Customer customer1 = new Customer("Jan Kowalski",
            "jan.kowalski@example.com", "123-456-789");

        Customer customer2 = new Customer("Anna Nowak",
            "anna.nowak@example.com", "987-654-321");

        // Create rentals
        Rental rental1 = new Rental(car1, customer1, 5);
        Rental rental2 = new Rental(car2, customer2, 3);

        // Display first rental
        rental1.DisplayRental();

        Console.WriteLine("\n--------------------\n");

        // Display second rental
        rental2.DisplayRental();
    }
}
