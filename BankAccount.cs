namespace BankAccountsApp
{
    public class BankAccount
    {
        // Properties
        public string Owner { get; set; }
        public Guid AccountNumber { get; set; }

        public decimal Balance { get; protected set; }



        public BankAccount(string Owner)
        {

            this.Owner = Owner;
            AccountNumber = Guid.NewGuid();
            Balance = 0;

        }


        public virtual string Deposit(decimal amount)
        {


            if (amount <= 0)
            {
                return "You cannot deposit $" + amount;
            }

            if (amount > 20000)
            {
                return "AML deposit limit reach";
            }

            Balance += amount;


            return "Deposit completed successfully";
        }
        public string Withdraw(decimal amount)
        {


            if (amount <= 0)
            {
                return "You cannot withdraw $" + amount;
            }

            if (amount > Balance)
            {
                return "You dont have enough money";
            }

            Balance -= amount;


            return "Withdraw completed successfully";
        }

    }
}
