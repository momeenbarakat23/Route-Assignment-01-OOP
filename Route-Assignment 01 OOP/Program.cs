
#region Part1


#region ClassvsStruct
//using Route_Assignment_01_OOP;

//var classRef = new ClassReferenceType();
//classRef.Name = "Ali";
//var classRef2 = classRef;
//classRef2.Name = "Veli";
//Console.WriteLine(classRef.Name);//"Veli"

//var structVal = new StructValueType();
//structVal.Name = "Ali";
//var structVal2 = structVal;
//structVal2.Name = "Veli";
//Console.WriteLine(structVal.Name);//"Ali"

#endregion

#region PublicVsPrivet

//using Route_Assignment_01_OOP;

//BankAccount acc = new BankAccount();

//acc.Owner = "Momeen"; //  allowed because Owner is a public field
//// acc.Balance = 1000;  Error

//acc.Deposit(1000);
//Console.WriteLine(acc.GetBalance());
#endregion

#region ClassLibrary
//using Route_Assignment_01_OOP;

//MathHelper m = new MathHelper();
//Console.WriteLine(m.Add(2, 3));
#endregion

#endregion


#region Part2
using Route_Assignment_01_OOP.Movie_Ticket_Booking_System;

Console.Write("Enter Movie Name: ");
string movie = Console.ReadLine();

// Ticket Type
Console.Write("Enter Ticket Type (0 = Standard, 1 = VIP, 2 = IMAX): ");
if (!int.TryParse(Console.ReadLine(), out int typeInput) ||
    !Enum.IsDefined(typeof(TicketType), typeInput))
{
    Console.WriteLine("Invalid ticket type.");
    return;
}
TicketType type = (TicketType)typeInput;

// Seat Row
Console.Write("Enter Seat Row (A, B, C...): ");
char row = Console.ReadLine().ToUpper()[0];
if (!char.IsLetter(row))
{
    Console.WriteLine("Invalid row.");
    return;
}

// Seat Number
Console.Write("Enter Seat Number: ");
if (!int.TryParse(Console.ReadLine(), out int number) || number <= 0)
{
    Console.WriteLine("Invalid seat number.");
    return;
}

// Price
Console.Write("Enter Price: ");
if (!double.TryParse(Console.ReadLine(), out double price) || price <= 0)
{
    Console.WriteLine("Invalid price.");
    return;
}

// Discount
Console.Write("Enter Discount Amount: ");
double.TryParse(Console.ReadLine(), out double discount);

// Create Ticket
Ticket ticket = new Ticket(movie, type, new Seat(row, number), price);


Console.WriteLine("\n===== Ticket Info =====");
ticket.PrintTicket();

Console.WriteLine("\n===== After Discount =====");
Console.WriteLine($"Discount Before : {discount:F2}");

ticket.ApplyDiscount(ref discount);

Console.WriteLine($"Discount After  : {discount:F2}");

ticket.PrintTicket();
#endregion

