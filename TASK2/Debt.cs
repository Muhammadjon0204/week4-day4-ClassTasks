using System;

namespace TASK2;

public class Debt
{

    private double _balance;
    private double _interestrate;
    public Debt(double balance, double rate)
    {
        _balance = balance;
        _interestrate = rate;
    }
    public void WaitOneYear()
    {
        _balance+=_balance*_interestrate;  
    }
    public void PrintBalance()
    {
        System.Console.WriteLine($"Your marrage balance is : {_balance}");
    }


  


}
