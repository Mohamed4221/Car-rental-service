
class Car:
    def __init__(self, brand, model, car_type, daily_price):
        self.brand = brand
        self.model = model
        self.car_type = car_type
        self.daily_price = daily_price

    def display_info(self):
        print(f"Car: {self.brand} {self.model}")
        print(f"Type: {self.car_type}")
        print(f"Daily price: {self.daily_price:.2f} PLN")


class Customer:
    def __init__(self, name, email, phone):
        self.name = name
        self.email = email
        self.phone = phone

    def display_info(self):
        print(f"Customer: {self.name}")
        print(f"Email: {self.email}")
        print(f"Phone: {self.phone}")


class Rental:
    def __init__(self, car, customer, days):
        self.car = car
        self.customer = customer
        self.days = days

    def calculate_cost(self):
        return self.car.daily_price * self.days

    def display_rental(self):
        print("Rental information:")
        self.customer.display_info()
        print("---")
        self.car.display_info()
        print(f"Rental duration: {self.days} days")
        print(f"Total cost: {self.calculate_cost():.2f} PLN")



if __name__ == "__main__":

    # Create cars
    car1 = Car("Toyota", "Corolla", "Economy", 100.0)
    car2 = Car("BMW", "X5", "SUV", 250.0)
    car3 = Car("Mercedes", "C-Class", "Luxury", 300.0)

    # Create customers
    customer1 = Customer("Jan Kowalski",
                         "jan.kowalski@example.com",
                         "123-456-789")

    customer2 = Customer("Anna Nowak",
                         "anna.nowak@example.com",
                         "987-654-321")

    # Create rentals
    rental1 = Rental(car1, customer1, 5)
    rental2 = Rental(car2, customer2, 3)

    # Display first rental
    rental1.display_rental()

    print("\n--------------------\n")

    # Display second rental
    rental2.display_rental()
