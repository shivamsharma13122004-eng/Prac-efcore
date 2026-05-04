using System;

interface IBilling { decimal Calc(int u); }

class Flat : IBilling { public decimal Calc(int u) => 500; }
class Usage : IBilling { public decimal Calc(int u) => u * 10; 
class Discount
{
    public static decimal Apply(decimal amt) => amt * 0.9m; 
}


class Invoice
{
    public decimal Amount;
    public string State = "Draft";

    public void FinalizeInv()
    {
        if (State == "Draft") State = "Finalized";
    }

    public void Pay()
    {
        if (State == "Finalized") State = "Paid";
    }
}

class Program
{
    static void Main()
    {
        IBilling b = new Usage(); 

        decimal amt = b.Calc(100);     
        amt = Discount.Apply(amt);      

        Invoice i = new Invoice();
        i.Amount = amt;

        i.FinalizeInv();
        i.Pay();

        Console.WriteLine("Amount: " + i.Amount);
        Console.WriteLine("State: " + i.State);
    }
}
