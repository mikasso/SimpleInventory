-- Seed script for SimpleInventory PostgreSQL database
-- Inserts 5 products and 2 customers

-- Insert Products
INSERT INTO "Products" ("Id", "Name", "Description", "Price", "Stock")
VALUES
    ('550e8400-e29b-41d4-a716-446655440001'::uuid, 'Laptop Pro', 'High-performance laptop with 16GB RAM', 1299.99, 15),
    ('550e8400-e29b-41d4-a716-446655440002'::uuid, 'Wireless Mouse', 'Ergonomic wireless mouse with 2.4GHz connectivity', 29.99, 150),
    ('550e8400-e29b-41d4-a716-446655440003'::uuid, 'USB-C Hub', 'Multi-port USB-C hub with HDMI and SD card reader', 79.99, 45),
    ('550e8400-e29b-41d4-a716-446655440004'::uuid, 'Mechanical Keyboard', 'RGB mechanical keyboard with cherry MX switches', 149.99, 30),
    ('550e8400-e29b-41d4-a716-446655440005'::uuid, 'Monitor 4K', '27-inch 4K Ultra HD monitor with 60Hz refresh rate', 449.99, 8);

-- Insert Customers
INSERT INTO "Customers" ("Id", "FullName", "Location")
VALUES
    ('650e8400-e29b-41d4-a716-446655440001'::uuid, 'John Smith', 0),
    ('650e8400-e29b-41d4-a716-446655440002'::uuid, 'Maria Garcia', 1);

-- Note: Location enum values: 0 = USA, 1 = EU, 2 = ASIA
