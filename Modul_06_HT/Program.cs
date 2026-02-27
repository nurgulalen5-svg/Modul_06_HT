using System;
using System.Collections.Generic;

// Стратегия 

interface IPaymentStrategy
{
    void Pay(int money);
}

class Card : IPaymentStrategy
{
    public void Pay(int money)
    {
        Console.WriteLine("Оплата картой: " + money);
    }
}

class PayPal : IPaymentStrategy
{
    public void Pay(int money)
    {
        Console.WriteLine("Оплата PayPal: " + money);
    }
}

class Crypto : IPaymentStrategy
{
    public void Pay(int money)
    {
        Console.WriteLine("Оплата наличными: " + money);
    }
}

class Payment
{
    public IPaymentStrategy strategy;

    public void DoPay(int money)
    {
        strategy.Pay(money);
    }
}

// Наблюдатель

interface IObserver
{
    void Update(string name, double value);
}

class CurrencyExchange
{
    List<IObserver> observers = new List<IObserver>();

    public void Add(IObserver o)
    {
        observers.Add(o);
    }

    public void Remove(IObserver o)
    {
        observers.Remove(o);
    }

    public void SetRate(string name, double value)
    {
        foreach (var o in observers)
            o.Update(name, value);
    }
}

class Bank : IObserver
{
    public void Update(string name, double value)
    {
        Console.WriteLine("Банк получил курс " + name + " " + value);
    }
}

class Trader : IObserver
{
    public void Update(string name, double value)
    {
        Console.WriteLine("Трейдер смотрит изменения");
    }
}

class App : IObserver
{
    public void Update(string name, double value)
    {
        Console.WriteLine("Приложение обновилось");
    }
}

class Program
{
    static void Main()
    {
        Payment payment = new Payment();

        Console.WriteLine("Выберите оплату: 1.карта 2.paypal 3.наличные");
        string x = Console.ReadLine();

        if (x == "1") payment.strategy = new Card();
        else if (x == "2") payment.strategy = new PayPal();
        else payment.strategy = new Crypto();

        payment.DoPay(1000);

        Console.WriteLine();

        CurrencyExchange exchange = new CurrencyExchange();

        Bank bank = new Bank();
        Trader trader = new Trader();
        App app = new App();

        exchange.Add(bank);
        exchange.Add(trader);
        exchange.Add(app);

        exchange.SetRate("USD", 497);

        exchange.Remove(trader);

        exchange.SetRate("EUR", 584);
    }
}