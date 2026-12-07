DELETE FROM Cars;
DBCC CHECKIDENT ('Cars', RESEED, 0);

INSERT INTO Cars (CarName, CarType, PricePerDay, IsAvailable, FuelType) VALUES 
('Ford Mustang', 'SuperCar', 150, 1, 'Petrol'),
('Jeep Wrangler', 'SUV', 110, 0, 'Petrol'),
('Tesla Model 3', 'Electric', 120, 0, 'Electric'),
('Land Rover Defender', 'SUV', 180, 1, 'Diesel'),
('Toyota Prius', 'FamilyCar', 55, 1, 'Hybrid'),
('Dodge Challenger', 'SportsCar', 140, 0, 'Petrol'),
('Kia Carnival', 'FamilyCar', 85, 1, 'Diesel'),
('Honda CR-V', 'SUV', 80, 1, 'Hybrid'),
('Porsche 911', 'Supercar', 350, 1, 'Petrol'),
('Chevrolet Silverado', 'Truck', 95, 0, 'Diesel'),
('Nissan Leaf', 'FamilyCar', 65, 1, 'Electric'),
('Lexus ES 300h', 'Truck', 110, 0, 'Hybrid'),
('BMW X5', 'Luxury SUV', 130, 1, 'Diesel'),
('Mazda MX-5', 'SportsCar', 90, 1, 'Petrol'),
('Rivian R1T', ' Truck', 140, 1, 'Electric'),
('Volkswagen Golf', 'FamilyCar', 60, 1, 'Petrol'),
('Toyota RAV4 Prime', 'SUV', 90, 0, 'Hybrid'),
('Audi e-tron GT', 'Supercar', 200, 1, 'Electric'),
('Ford F-250', 'Truck', 100, 1, 'Diesel'),
('Ford Escape', 'SUV', 75, 1, 'Hybrid');
INSERT INTO Cars (CarName, CarType, PricePerDay, IsAvailable, FuelType) VALUES
('Chevrolet Bolt EV', 'FamilyCar', 70, 1, 'Electric'),
('Dodge Durango', 'SUV', 95, 0, 'Petrol'),
('Hyundai Kona Electric', 'FamilyCar', 80, 1, 'Electric'),
('Jaguar F-Type', 'SportsCar', 160, 1, 'Petrol'),
('Subaru Outback', 'SUV', 85, 1, 'Petrol'),
('GMC Sierra 1500', 'Truck', 105, 0, 'Diesel'),
('Mercedes-Benz GLE', 'Luxury SUV', 150, 1, 'Diesel'),
('Chevrolet Camaro', 'Muscle', 130, 0, 'Petrol'),
('Volvo XC90', 'Luxury SUV', 140, 1, 'Hybrid'),
('Mini Cooper SE', 'FamilyCar', 75, 1, 'Electric');