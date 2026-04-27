namespace Route_Assignment_01_OOP
{
    class BankAccount
    {
        public string Owner;     // available to everyone (public field)   
        private double Balance;  // only available inside the class (private field)

        public void Deposit(double amount)
        {
            Balance += amount;
        }

        public double GetBalance()
        {
            return Balance;
        }
    }
}
