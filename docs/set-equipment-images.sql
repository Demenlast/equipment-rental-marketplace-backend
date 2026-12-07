-- Set ImageUrl for all 24 equipment items.
-- Images are hosted by the frontend on Vercel: public/equipment/<file>.jpg
-- Matching by Name, so the script does not depend on Id order. Safe to run more than once.

UPDATE "Equipment" SET "ImageUrl" = 'https://equipment-rental-marketplace-one.vercel.app/equipment/epson-projector.jpg' WHERE "Name" = 'Epson Projector';
UPDATE "Equipment" SET "ImageUrl" = 'https://equipment-rental-marketplace-one.vercel.app/equipment/canon-eos-r6.jpg' WHERE "Name" = 'Canon EOS R6';
UPDATE "Equipment" SET "ImageUrl" = 'https://equipment-rental-marketplace-one.vercel.app/equipment/dji-mini-4-pro.jpg' WHERE "Name" = 'DJI Mini 4 Pro';
UPDATE "Equipment" SET "ImageUrl" = 'https://equipment-rental-marketplace-one.vercel.app/equipment/karcher-k5.jpg' WHERE "Name" = 'Karcher K5';
UPDATE "Equipment" SET "ImageUrl" = 'https://equipment-rental-marketplace-one.vercel.app/equipment/bosch-drill.jpg' WHERE "Name" = 'Bosch Professional Drill';
UPDATE "Equipment" SET "ImageUrl" = 'https://equipment-rental-marketplace-one.vercel.app/equipment/concrete-mixer.jpg' WHERE "Name" = 'Concrete Mixer 160 L';
UPDATE "Equipment" SET "ImageUrl" = 'https://equipment-rental-marketplace-one.vercel.app/equipment/stihl-ms-180.jpg' WHERE "Name" = 'Stihl Chainsaw MS 180';
UPDATE "Equipment" SET "ImageUrl" = 'https://equipment-rental-marketplace-one.vercel.app/equipment/jbl-partybox-310.jpg' WHERE "Name" = 'JBL PartyBox 310';
UPDATE "Equipment" SET "ImageUrl" = 'https://equipment-rental-marketplace-one.vercel.app/equipment/gardena-hedge-trimmer.jpg' WHERE "Name" = 'Hedge Trimmer Gardena';
UPDATE "Equipment" SET "ImageUrl" = 'https://equipment-rental-marketplace-one.vercel.app/equipment/bosch-gll-3-80.jpg' WHERE "Name" = 'Laser Level Bosch GLL 3-80';
UPDATE "Equipment" SET "ImageUrl" = 'https://equipment-rental-marketplace-one.vercel.app/equipment/makita-angle-grinder.jpg' WHERE "Name" = 'Makita Angle Grinder 125 mm';
UPDATE "Equipment" SET "ImageUrl" = 'https://equipment-rental-marketplace-one.vercel.app/equipment/dewalt-impact-driver.jpg' WHERE "Name" = 'DeWalt Cordless Impact Driver';
UPDATE "Equipment" SET "ImageUrl" = 'https://equipment-rental-marketplace-one.vercel.app/equipment/husqvarna-lawn-mower.jpg' WHERE "Name" = 'Husqvarna Lawn Mower';
UPDATE "Equipment" SET "ImageUrl" = 'https://equipment-rental-marketplace-one.vercel.app/equipment/karcher-puzzi-10-1.jpg' WHERE "Name" = 'Karcher Carpet Cleaner Puzzi 10/1';
UPDATE "Equipment" SET "ImageUrl" = 'https://equipment-rental-marketplace-one.vercel.app/equipment/xiaomi-scooter-4-pro.jpg' WHERE "Name" = 'Electric Scooter Xiaomi 4 Pro';
UPDATE "Equipment" SET "ImageUrl" = 'https://equipment-rental-marketplace-one.vercel.app/equipment/scaffold-tower.jpg' WHERE "Name" = 'Aluminium Scaffold Tower';
UPDATE "Equipment" SET "ImageUrl" = 'https://equipment-rental-marketplace-one.vercel.app/equipment/dji-avata-2.jpg' WHERE "Name" = 'DJI Avata 2';
UPDATE "Equipment" SET "ImageUrl" = 'https://equipment-rental-marketplace-one.vercel.app/equipment/cargo-trailer.jpg' WHERE "Name" = 'Cargo Trailer 750 kg';
UPDATE "Equipment" SET "ImageUrl" = 'https://equipment-rental-marketplace-one.vercel.app/equipment/bosch-gbh-2-28.jpg' WHERE "Name" = 'Bosch Rotary Hammer GBH 2-28';
UPDATE "Equipment" SET "ImageUrl" = 'https://equipment-rental-marketplace-one.vercel.app/equipment/gopro-hero12.jpg' WHERE "Name" = 'GoPro HERO12';
UPDATE "Equipment" SET "ImageUrl" = 'https://equipment-rental-marketplace-one.vercel.app/equipment/sony-a7-iv.jpg' WHERE "Name" = 'Sony A7 IV';
UPDATE "Equipment" SET "ImageUrl" = 'https://equipment-rental-marketplace-one.vercel.app/equipment/shure-sm58.jpg' WHERE "Name" = 'Shure SM58 Microphone Set';
UPDATE "Equipment" SET "ImageUrl" = 'https://equipment-rental-marketplace-one.vercel.app/equipment/honda-eu22i.jpg' WHERE "Name" = 'Honda Generator EU22i';

-- Check: should return only Metabo Circular Saw (no photo yet)
SELECT "Id", "Name" FROM "Equipment" WHERE "ImageUrl" IS NULL;
