namespace BankAccountsApp
{
    public class SavingsAccounts : BankAccount
    {



        public decimal IntersetRate { get; set; }
        public SavingsAccounts(string owner, decimal interestRate) : base(owner + " (" + interestRate + "%)")
        {
            IntersetRate = interestRate;

        }

        public string Deposit(decimal amount)
        {


            if (amount <= 0)
            {
                return "You cannot deposit $" + amount;
            }

            if (amount > 20000)
            {
                return "AML deposit limit reach";
            }

            decimal interestAmount = (IntersetRate / 100) * amount;
            Balance += amount + interestAmount;


            return "Deposit completed successfully";
        }

    }
}
