namespace Homework2;

class Question2
{
    class BankAccount
    {
        private int _balance;
        public int Balance
        {
            get { return _balance; }
            set { _balance = value; }
        }

        internal void Withdraw(double amount)
        {
            Balance -= Convert.ToInt32(amount);
        }

        internal void Deposit(double amount)
        {
            Balance += Convert.ToInt32(amount);
        }

        public void ShowBalance()
        {
            WriteLine($"You have {Balance:C} in your bank account");
        }
    }

    public static void Q2()
    {
        BankAccount bankAccount = new();

        bankAccount.ShowBalance();
        bankAccount.Deposit(100);
        bankAccount.ShowBalance();

        bankAccount.Withdraw(50);
        bankAccount.ShowBalance();
    }
}