-- Additional sample equipment for the catalog.
-- Same format as docs/seed-equipment.sql: safe to run more than once,
-- rows whose Name already exists are skipped.

INSERT INTO "Equipment"
    ("Name", "Description", "Category",
     "PricePerDay", "ImageUrl", "IsAvailable")
SELECT *
FROM (VALUES
    ('Makita Angle Grinder 125 mm', 'Angle grinder for cutting and grinding metal and stone', 'Power Tools', 12.00, NULL::text, true),
    ('DeWalt Cordless Impact Driver', '18V impact driver with two batteries and charger', 'Power Tools', 14.00, NULL, true),
    ('Bosch Rotary Hammer GBH 2-28', 'SDS-plus rotary hammer for drilling concrete', 'Power Tools', 18.00, NULL, true),
    ('Metabo Circular Saw', 'Circular saw for wood, 190 mm blade', 'Power Tools', 16.00, NULL, false),
    ('Concrete Mixer 160 L', 'Electric concrete mixer for small construction jobs', 'Construction', 30.00, NULL, true),
    ('Aluminium Scaffold Tower', 'Mobile scaffold tower, working height up to 5 m', 'Construction', 40.00, NULL, true),
    ('Laser Level Bosch GLL 3-80', 'Self-levelling line laser for interior works', 'Construction', 20.00, NULL, true),
    ('Husqvarna Lawn Mower', 'Petrol lawn mower with grass collector', 'Garden', 28.00, NULL, true),
    ('Stihl Chainsaw MS 180', 'Petrol chainsaw for cutting firewood and branches', 'Garden', 25.00, NULL, true),
    ('Hedge Trimmer Gardena', 'Electric hedge trimmer, 50 cm blade', 'Garden', 10.00, NULL, false),
    ('Cargo Trailer 750 kg', 'Car trailer for transporting furniture and materials', 'Transport', 35.00, NULL, true),
    ('Electric Scooter Xiaomi 4 Pro', 'Electric scooter with up to 45 km range', 'Transport', 22.00, NULL, true),
    ('JBL PartyBox 310', 'Portable party speaker with microphone input', 'Audio & Video', 30.00, NULL, true),
    ('Shure SM58 Microphone Set', 'Two vocal microphones with stands and cables', 'Audio & Video', 15.00, NULL, true),
    ('Sony A7 IV', 'Full-frame mirrorless camera with 28-70 mm lens', 'Photography', 55.00, NULL, true),
    ('GoPro HERO12', 'Action camera with waterproof case and mounts', 'Photography', 20.00, NULL, true),
    ('DJI Avata 2', 'FPV drone with goggles and motion controller', 'Drones', 50.00, NULL, true),
    ('Honda Generator EU22i', 'Quiet inverter generator, 2.2 kW', 'Electronics', 45.00, NULL, true),
    ('Karcher Carpet Cleaner Puzzi 10/1', 'Spray extraction cleaner for carpets and upholstery', 'Cleaning Equipment', 25.00, NULL, true)
) AS seed(name, description, category, price, image, available)
WHERE NOT EXISTS (
    SELECT 1 FROM "Equipment"
    WHERE "Equipment"."Name" = seed.name
);
