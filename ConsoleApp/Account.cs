using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp
{
    public class Account
    {
        public AccountState state = AccountState.New;
        public string name;
        public string address;
        public int accountNumber;
        public int balance;
        public int overdraft;

        public void Deposit(int amount)
        {
            balance = balance + amount;
        }

        public bool Withdraw(int amount)
        {
            if (balance < amount) return false;
            balance = balance - amount;
            return true;
        }
    };
}
