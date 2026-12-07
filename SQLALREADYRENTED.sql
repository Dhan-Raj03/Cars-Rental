DECLARE @NewCarId INT;

INSERT INTO Cars (CarName, CarType, FuelType, PricePerDay, IsAvailable) VALUES ('Jeep Grand Cherokee', 'SUV', 'Petrol', 105.00, 0);
SET @NewCarId = SCOPE_IDENTITY();
INSERT INTO Booking (CarId, CustomerName, TotalDays, TotalAmount) VALUES (@NewCarId, 'Alice Johnson', 5, 525.00);

INSERT INTO Cars (CarName, CarType, FuelType, PricePerDay, IsAvailable) VALUES ('Mini Electric', 'City car', 'Full electric', 90.00, 0);
SET @NewCarId = SCOPE_IDENTITY();
INSERT INTO Booking (CarId, CustomerName, TotalDays, TotalAmount) VALUES (@NewCarId, 'Bob Smith', 2, 180.00);

INSERT INTO Cars (CarName, CarType, FuelType, PricePerDay, IsAvailable) VALUES ('Jaguar F-Type', 'Sports car', 'Petrol', 115.00, 0);
SET @NewCarId = SCOPE_IDENTITY();
INSERT INTO Booking (CarId, CustomerName, TotalDays, TotalAmount) VALUES (@NewCarId, 'Charlie Brown', 1, 115.00);

INSERT INTO Cars (CarName, CarType, FuelType, PricePerDay, IsAvailable) VALUES ('Toyota Prius', 'Family car', 'Hybrid', 120.00, 0);
SET @NewCarId = SCOPE_IDENTITY();
INSERT INTO Booking (CarId, CustomerName, TotalDays, TotalAmount) VALUES (@NewCarId, 'David Wilson', 7, 840.00);

INSERT INTO Cars (CarName, CarType, FuelType, PricePerDay, IsAvailable) VALUES ('Audi Q5', 'SUV', 'Diesel', 105.00, 0);
SET @NewCarId = SCOPE_IDENTITY();
INSERT INTO Booking (CarId, CustomerName, TotalDays, TotalAmount) VALUES (@NewCarId, 'Eva Green', 3, 315.00);

INSERT INTO Cars (CarName, CarType, FuelType, PricePerDay, IsAvailable) VALUES ('Volkswagen Up!', 'City car', 'Petrol', 40.00, 0);
SET @NewCarId = SCOPE_IDENTITY();
INSERT INTO Booking (CarId, CustomerName, TotalDays, TotalAmount) VALUES (@NewCarId, 'Frank Castle', 4, 160.00);

INSERT INTO Cars (CarName, CarType, FuelType, PricePerDay, IsAvailable) VALUES ('Peugeot 508', 'Family car', 'Diesel', 90.00, 0);
SET @NewCarId = SCOPE_IDENTITY();
INSERT INTO Booking (CarId, CustomerName, TotalDays, TotalAmount) VALUES (@NewCarId, 'Grace Hopper', 2, 180.00);

INSERT INTO Cars (CarName, CarType, FuelType, PricePerDay, IsAvailable) VALUES ('Audi e-tron GT', 'Sports car', 'Full electric', 165.00, 0);
SET @NewCarId = SCOPE_IDENTITY();
INSERT INTO Booking (CarId, CustomerName, TotalDays, TotalAmount) VALUES (@NewCarId, 'Harry Potter', 5, 825.00);

INSERT INTO Cars (CarName, CarType, FuelType, PricePerDay, IsAvailable) VALUES ('Lexus NX', 'SUV', 'Hybrid', 135.00, 0);
SET @NewCarId = SCOPE_IDENTITY();
INSERT INTO Booking (CarId, CustomerName, TotalDays, TotalAmount) VALUES (@NewCarId, 'Ian McKellen', 3, 405.00);

INSERT INTO Cars (CarName, CarType, FuelType, PricePerDay, IsAvailable) VALUES ('Renault Clio', 'City car', 'Diesel', 40.00, 0);
SET @NewCarId = SCOPE_IDENTITY();
INSERT INTO Booking (CarId, CustomerName, TotalDays, TotalAmount) VALUES (@NewCarId, 'Jack Sparrow', 6, 240.00);

INSERT INTO Cars (CarName, CarType, FuelType, PricePerDay, IsAvailable) VALUES ('Mazda 6', 'Family car', 'Petrol', 90.00, 0);
SET @NewCarId = SCOPE_IDENTITY();
INSERT INTO Booking (CarId, CustomerName, TotalDays, TotalAmount) VALUES (@NewCarId, 'Karen Gillan', 2, 180.00);

INSERT INTO Cars (CarName, CarType, FuelType, PricePerDay, IsAvailable) VALUES ('Toyota Supra', 'Sports car', 'Petrol', 115.00, 0);
SET @NewCarId = SCOPE_IDENTITY();
INSERT INTO Booking (CarId, CustomerName, TotalDays, TotalAmount) VALUES (@NewCarId, 'Liam Neeson', 1, 115.00);

INSERT INTO Cars (CarName, CarType, FuelType, PricePerDay, IsAvailable) VALUES ('Hyundai Ioniq 5', 'SUV', 'Full electric', 155.00, 0);
SET @NewCarId = SCOPE_IDENTITY();
INSERT INTO Booking (CarId, CustomerName, TotalDays, TotalAmount) VALUES (@NewCarId, 'Mike Tyson', 4, 620.00);

INSERT INTO Cars (CarName, CarType, FuelType, PricePerDay, IsAvailable) VALUES ('Suzuki Swift', 'City car', 'Hybrid', 70.00, 0);
SET @NewCarId = SCOPE_IDENTITY();
INSERT INTO Booking (CarId, CustomerName, TotalDays, TotalAmount) VALUES (@NewCarId, 'Nancy Drew', 2, 140.00);

INSERT INTO Cars (CarName, CarType, FuelType, PricePerDay, IsAvailable) VALUES ('Tesla Model 3', 'Family car', 'Full electric', 140.00, 0);
SET @NewCarId = SCOPE_IDENTITY();
INSERT INTO Booking (CarId, CustomerName, TotalDays, TotalAmount) VALUES (@NewCarId, 'Oscar Isaac', 5, 700.00);

INSERT INTO Cars (CarName, CarType, FuelType, PricePerDay, IsAvailable) VALUES ('BMW i8', 'Sports car', 'Hybrid', 145.00, 0);
SET @NewCarId = SCOPE_IDENTITY();
INSERT INTO Booking (CarId, CustomerName, TotalDays, TotalAmount) VALUES (@NewCarId, 'Peter Parker', 3, 435.00);

INSERT INTO Cars (CarName, CarType, FuelType, PricePerDay, IsAvailable) VALUES ('Range Rover Evoque', 'SUV', 'Diesel', 105.00, 0);
SET @NewCarId = SCOPE_IDENTITY();
INSERT INTO Booking (CarId, CustomerName, TotalDays, TotalAmount) VALUES (@NewCarId, 'Quentin Tarantino', 2, 210.00);

INSERT INTO Cars (CarName, CarType, FuelType, PricePerDay, IsAvailable) VALUES ('Peugeot 108', 'City car', 'Petrol', 40.00, 0);
SET @NewCarId = SCOPE_IDENTITY();
INSERT INTO Booking (CarId, CustomerName, TotalDays, TotalAmount) VALUES (@NewCarId, 'Rachel Green', 1, 40.00);

INSERT INTO Cars (CarName, CarType, FuelType, PricePerDay, IsAvailable) VALUES ('Vauxhall Insignia', 'Family car', 'Petrol', 90.00, 0);
SET @NewCarId = SCOPE_IDENTITY();
INSERT INTO Booking (CarId, CustomerName, TotalDays, TotalAmount) VALUES (@NewCarId, 'Steve Jobs', 7, 630.00);

INSERT INTO Cars (CarName, CarType, FuelType, PricePerDay, IsAvailable) VALUES ('Rimac Nevera', 'Sports car', 'Full electric', 165.00, 0);
SET @NewCarId = SCOPE_IDENTITY();
INSERT INTO Booking (CarId, CustomerName, TotalDays, TotalAmount) VALUES (@NewCarId, 'Tony Hawk', 10, 1650.00);