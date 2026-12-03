INSERT INTO "Equipment"
    ("Name", "Description", "Category",
     "PricePerDay", "ImageUrl", "IsAvailable")
SELECT *
FROM (VALUES
    ('Bosch Professional Drill', 'Cordless professional drill', 'Power Tools', 15.00, NULL::text, true),
    ('Canon EOS R6', 'Mirrorless digital camera', 'Photography', 45.00, NULL, true),
    ('DJI Mini 4 Pro', 'Compact camera drone', 'Drones', 35.00, NULL, true),
    ('Epson Projector', 'Full HD projector', 'Electronics', 25.00, NULL, true),
    ('Karcher K5', 'High pressure washer', 'Cleaning Equipment', 20.00, NULL, false)
) AS seed(name, description, category, price, image, available)
WHERE NOT EXISTS (
    SELECT 1 FROM "Equipment"
    WHERE "Equipment"."Name" = seed.name
);