namespace BankAccountsApp
{
    public partial class Form1 : Form
    {
        // Convention: Global Variables capitalized
        List<BankAccount> BankAccounts = new List<BankAccount>();
        public Form1()
        {
            InitializeComponent();



        }
        private void BankAccountsGrid_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            MessageBox.Show("Cell clicked!");
        }




        private void CreateAccountBtn_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(OwnerTxt.Text))
            {
                return;
            }

            if (InterestRateNum.Value > 0)
            {
                SavingsAccounts savingAccount = new SavingsAccounts(OwnerTxt.Text, InterestRateNum.Value);

                BankAccounts.Add(savingAccount);
            }
            else
            {

                BankAccount bankAccount = new BankAccount(OwnerTxt.Text);
                BankAccounts.Add(bankAccount);
            }


            RefreshGrid();
            OwnerTxt.Text = "";
            InterestRateNum.Value = 0;
        }

        private void RefreshGrid()
        {
            BankAccountsGrid.DataSource = null;
            BankAccountsGrid.DataSource = BankAccounts;
        }

        private void DepositBtn_Click(object sender, EventArgs e)
        {
            if (BankAccountsGrid.SelectedRows.Count == 1)
            {

                BankAccount selectedBankAccount = BankAccountsGrid.SelectedRows[0].DataBoundItem as BankAccount;

                string message = selectedBankAccount.Deposit(AmountNum.Value);
                RefreshGrid();
                AmountNum.Value = 0;
                MessageBox.Show(message);

            }
        }

        private void WithdrawBtn_Click(object sender, EventArgs e)
        {
            if (BankAccountsGrid.SelectedRows.Count == 1)
            {
                BankAccount selectedBankAccount = BankAccountsGrid.SelectedRows[0].DataBoundItem as BankAccount;


                if (selectedBankAccount?.Balance >= AmountNum.Value)
                {
                    string message = selectedBankAccount.Withdraw(AmountNum.Value);


                    RefreshGrid();
                    AmountNum.Value = 0;
                    MessageBox.Show(message);
                }
            }
        }


    }
}
