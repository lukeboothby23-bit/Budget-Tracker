--the usernames are all first-last names because it was easier--
INSERT OR IGNORE INTO Users (Username, Password, Email, TelNo)
VALUES 
("Obi-wan Kenobi", "HelloThere", "BestGeneral@TheRepublic.net", "07249632606"),
("Anakin Skywalker", "ItsWarCrimeOClock", "ControlledNotCrashed@the501.com", "07652936719"),
("Luke Skywalker", "NoIAmYourFather", "LukeSkyGuy@ANewHope.com", "07957480257"),
("Ahsoka Tano", "AiSHhHhWwWwWgIO", "PartnerInWarCrimes@the501.com", "07464975962"),
("Din Djarin", "GroguMyFave", "BeskarMan@StarkIndustries.com", "07862574692");

INSERT OR IGNORE INTO Users (Username, Password, Email, IsAdmin)
VALUES 
("Tom Bentlies", "ahpmnt0n!", "BentlyInc@DefBently.com", "1"),
("Tom Astleys", "NgGyUoGlYdNgRaAhY", "TheRickRoller@gmail.com", "1"),
("Tom Swifties", "AsWdAnTtbSeV", "TomionDirect@hotmail.co.uk", "1"),
("Tom Hummous", "Su0mmuh!", "hummous@hummous.hummous", "1"),
("Tom Westley", "zBoibdiRimbSkiz", "WestStreetLive@cheapClubs.com", "1");


INSERT OR IGNORE INTO Budgets (BudgetName, MaxBudget, UserID)
VALUES 
("War Crime Budget",1000000000 , 2),
("Clean up Budget",1000000 , 1),
("Pocket Money", 5000, 3),
("CHildcare Money", 100000, 2),
("Jedi Order Founding Funds", 10000, 4);

INSERT OR IGNORE INTO  Expenses (Ammount, BudgetID)
VALUES 
(10000000, 1),
(10000, 2),
(500, 3),
(600, 4),
(10000, 5);

INSERT INTO Catagories (ExpenseID, CatagoryName, CatagoryInfo)
VALUES 
(1, "New Spaceship Funds", "old one gone"),
(2, "Crashed Spaceship Cleanup Cost", "Controlled landing"),
(3, "Lightsaber Cleaner", ""),
(4, "Frog Soup", ""),
(5, "Temple Construction Costs","");

--INSERT OR IGNORE INTO UserFields(FieldName)
--VALUES 
--("Username"),
--("Password"),
--("TelNo"),
--("Email");

--INSERT OR IGNORE INTO AuditType (AuditName)
--VALUES 
--("CREATE"),
--("UPDATE"),
--("DELETE");