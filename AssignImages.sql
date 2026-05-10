USE LavanPOSDB;
GO

UPDATE Products SET ImagePath = 'default_milkshake.png' WHERE Name LIKE '%Milk%' OR Name LIKE '%Milo%' OR Name LIKE '%Coffee%';
UPDATE Products SET ImagePath = 'default_icecream.png' WHERE Name LIKE '%Ice Cream%' OR Name LIKE '%Salad%';
UPDATE Products SET ImagePath = 'default_juice.png' WHERE Name LIKE '%Juice%';
UPDATE Products SET ImagePath = 'default_snack.png' WHERE ImagePath IS NULL;
GO
