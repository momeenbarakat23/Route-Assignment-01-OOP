namespace Route_Assignment_01_OOP.Movie_Ticket_Booking_System
{
    class Ticket
    {
        public string MovieName;
        public TicketType Type;
        public Seat Seat;

        private double Price;

        public Ticket(string movieName, TicketType type, Seat seat, double price)
        {
            Init(movieName, type, seat, price);
        }

        public Ticket(string movieName)
        {
            Init(movieName, TicketType.Standard, new Seat('A', 1), 50);
        }

        private void Init(string movieName, TicketType type, Seat seat, double price)
        {
            MovieName = movieName;
            Type = type;
            Seat = seat;
            Price = price;
        }

        public double CalcTotal(double taxPercent)
        {
            return Price + (Price * taxPercent / 100);
        }

        public void ApplyDiscount(ref double discountAmount)
        {
            if (discountAmount > 0 && discountAmount <= Price)
            {
                Price -= discountAmount;
                discountAmount = 0;
            }
        }

        public void PrintTicket()
        {
            var tax = Price * 0.14;

            Console.WriteLine($"Movie: {MovieName}");
            Console.WriteLine($"Type: {Type}");
            Console.WriteLine($"Seat: {Seat.Row}{Seat.Number}");
            Console.WriteLine($"Price: {Price}");
            Console.WriteLine($"Total (14% tax) : {Price + tax}");
        }
    }
}
