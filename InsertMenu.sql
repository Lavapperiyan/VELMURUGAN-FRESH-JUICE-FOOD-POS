USE LavanPOSDB;
GO

DELETE FROM SalesDetails;
DELETE FROM Sales;
DELETE FROM Products;
DBCC CHECKIDENT ('Products', RESEED, 0);
GO

INSERT INTO Products (Name, Barcode, Price, Quantity) VALUES 
(N'ஆப்பிள் Apple Milk Shake', '001', 400.00, 0),
(N'அன்னாசி Pineapple Milk Shake', '002', 350.00, 0),
(N'மாம்பழம் Mango Milk Shake', '003', 350.00, 0),
(N'அவகாடோ Avocado Milk Shake', '004', 350.00, 0),
(N'மாதுளை Pomegranate Milk Shake', '005', 650.00, 0),
(N'விளாம்பழம் Woodapple Milk Shake', '006', 270.00, 0),
(N'வத்தாப்பழம் Watermelon Milk Shake', '007', 250.00, 0),
(N'பப்பாசி Papaya Milk Shake', '008', 250.00, 0),
(N'வாழைப்பழம் Banana Milk Shake', '009', 200.00, 0),
(N'திராட்சை Grapes Milk Shake', '010', 400.00, 0),
(N'பேரிச்சை Dates Milk Shake', '011', 240.00, 0),
(N'பேரிச்சை + பாதாம் Dates + Batham Milk Shake', '012', 240.00, 0),
(N'பாதாம் Batham Milk Shake', '013', 250.00, 0),
(N'ரோஸ்மில்க் Rose Milk', '014', 220.00, 0),
(N'சாக்லேட் மில்க் ஷேக் Chocolate Milk Shake', '015', 300.00, 0),
(N'சாக்லேட் மில்க் ஷேக் Chocolate Milk Shake (With Ice Cream)', '016', 350.00, 0),
(N'வனிலா மில்க் ஷேக் Vanilla Milk Shake', '017', 300.00, 0),
(N'வனிலா மில்க் ஷேக் Vanilla Milk Shake (With Ice Cream)', '018', 350.00, 0),
(N'ஸ்ட்ராபெர்ரி மில்க் ஷேக் Strawberry Milk Shake', '019', 300.00, 0),
(N'ஸ்ட்ராபெர்ரி மில்க் ஷேக் Strawberry Milk Shake (With Ice Cream)', '020', 350.00, 0),
(N'ChitChat மில்க் ஷேக் ChitChat Milk Shake', '021', 350.00, 0),
(N'Oreo மில்க் ஷேக் Oreo Milk Shake', '022', 350.00, 0),
(N'காபி + மைலோ மில்க் ஷேக் Coffee + Milo Milk Shake', '023', 280.00, 0),
(N'மைலோ மேகா Milo Mega', '024', 350.00, 0),
(N'ஐஸ் காபி மேகா Ice Coffee Mega', '025', 350.00, 0),

(N'வனிலா நட்ஸ் Vanilla nuts Ice Cream', '026', 300.00, 0),
(N'சொக்லெட் நட்ஸ் Chocolate nuts Ice Cream', '027', 300.00, 0),
(N'மிக்ஸ் ஐஸ்கிரீம் Mix Ice Cream', '028', 300.00, 0),
(N'ஸ்பெஷல் Special Ice Cream', '029', 350.00, 0),
(N'மேகா ஸ்பெஷல் Mega Special Ice Cream', '030', 400.00, 0),
(N'சண்டே ஸ்பெஷல் Sundae Special Ice Cream', '031', 500.00, 0),
(N'புரூட் சலட் Fruit Salad', '032', 400.00, 0),
(N'புரூட் சலட் Fruit Salad (With Cream)', '033', 450.00, 0),

(N'ஆப்பிள் Apple Juice', '034', 350.00, 0),
(N'ஆரஞ்சு Orange Juice', '035', 280.00, 0),
(N'மாம்பழம் Mango Juice', '036', 300.00, 0),
(N'அன்னாசி Pineapple Juice', '037', 300.00, 0),
(N'விளாம்பழம் Woodapple Juice', '038', 250.00, 0),
(N'பப்பாசி Papaya Juice', '039', 200.00, 0),
(N'வத்தாப்பழம் Watermelon Juice', '040', 250.00, 0),
(N'அவகாடோ Avocado Juice', '041', 300.00, 0),
(N'பஷன்புரூட் Passionfruit Juice', '042', 250.00, 0),
(N'தேசிக்காய் Lemon Juice', '043', 150.00, 0),
(N'நெல்லி கிராஸ் Nelli Cross Juice', '044', 150.00, 0),
(N'இஞ்சி + தேசிக்காய் Ginger + Lemon Juice', '045', 200.00, 0),
(N'கற்றாழை + தேசிக்காய் Aloe vera + Lemon Juice', '046', 250.00, 0),
(N'கற்றாழை + இஞ்சி Aloe vera + Ginger Juice', '047', 250.00, 0),
(N'மிக்ஸ் புரூட் Mixed Fruit Juice', '048', 300.00, 0),
(N'பச்சை ஆப்பிள் Green Apple Juice', '049', 350.00, 0),
(N'மாதுளை Pomegranate Juice', '050', 600.00, 0),
(N'திராட்சை Grapes Juice', '051', 350.00, 0),

(N'வடை Vadai', '052', 0.00, 0),
(N'ரோல் Roll', '053', 0.00, 0),
(N'பற்ரீஸ் Patties', '054', 0.00, 0),
(N'சம்சா Samosa', '055', 0.00, 0),
(N'கேசரி Kesari', '056', 0.00, 0),
(N'வெஜ் கேக் Veg Cake', '057', 0.00, 0);
GO
