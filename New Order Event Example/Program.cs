using System;
public class OrderEventArgs : EventArgs
{
    public int OrderID { get;}
    public int OrderTotalPrice { get;}
    public string ClientEmail {  get;}

    public OrderEventArgs(int OrderID, int OrderTotalPrice, string ClientEmail)
    {
        this.OrderID = OrderID;
        this.OrderTotalPrice = OrderTotalPrice;
        this.ClientEmail = ClientEmail;
    }
}

public class Order
{
   public event EventHandler<OrderEventArgs> OnOrderCreated;

    public void CreatedOrder (int OrderID, int OrderTotalPrice, string ClientEmail)
    {
        Console.WriteLine("New Order Created; Now will notify everyone by raising the event.\n");
        if(OnOrderCreated != null)
            OnOrderCreated(this,  new OrderEventArgs(OrderID,  OrderTotalPrice,  ClientEmail));
    }
}

public class EmailService
{
    public void Subscribe (Order order)
    {
        order.OnOrderCreated += HandlNewOrder;
    }

    public void UnSubscribe(Order order)
    {
        order.OnOrderCreated -= HandlNewOrder;
    }

    public void HandlNewOrder(Object sender, OrderEventArgs e)
    {
        Console.WriteLine($"-----------Email Service------------");
        Console.WriteLine($"Email service object received a new order event");
        Console.WriteLine($"Order ID: {e.OrderID}");
        Console.WriteLine($"Order Price : {e.OrderTotalPrice}");
        Console.WriteLine($"Email :{e.ClientEmail}");
        Console.WriteLine($"\nSend an email ");
        Console.WriteLine($"------------------------------------");

        /*
         Here you write the code to handel shipping to the client
        */
        Console.WriteLine();
    }
}

public class SMSService
{
    public void  Subscribe(Order order)
    {
        order.OnOrderCreated += HandelNewOrder;
    }
    public void UnSubscribe(Order order)
    {
        order.OnOrderCreated -= HandelNewOrder;
    }
    public void HandelNewOrder(object sender , OrderEventArgs e)
    {
        Console.WriteLine($"-----------SMS Service------------");
        Console.WriteLine($"SMS service object received a new order event");
        Console.WriteLine($"Order ID: {e.OrderID}");
        Console.WriteLine($"Order Price : {e.OrderTotalPrice}");
        Console.WriteLine($"Email :{e.ClientEmail}");
        Console.WriteLine($"\nSend SMS ");
        Console.WriteLine($"------------------------------------");

        /*
         Here you write the code to handel shipping to the client
        */
        Console.WriteLine();
    }

}

public class ShippingService
{
    public void Subscribe(Order order)
    {
        order.OnOrderCreated += HandelNewOrder;
    }
    public void UnSubscribe(Order order)
    {
        order.OnOrderCreated -= HandelNewOrder;
    }
    public void HandelNewOrder(object sender, OrderEventArgs e)
    {
        Console.WriteLine($"-----------Shipping Service------------");
        Console.WriteLine($"Shipping service object received a new order event");
        Console.WriteLine($"Order ID: {e.OrderID}");
        Console.WriteLine($"Order Price : {e.OrderTotalPrice}");
        Console.WriteLine($"Email :{e.ClientEmail}");
        Console.WriteLine($"\n Handel Shipping");
        Console.WriteLine($"------------------------------------");

        /*
         Here you write the code to handel shipping to the client
        */
        Console.WriteLine();
    }
}

class program
{
    static void Main(string[] args)
    {
        var Order = new Order();
        EmailService EmailService = new EmailService();
        SMSService SMSService = new SMSService();
        ShippingService ShippingService = new ShippingService();    

        EmailService.Subscribe(Order);
        SMSService.Subscribe(Order);
        ShippingService.Subscribe(Order);
        //ShippingService.UnSubscribe(Order);

        Order.CreatedOrder(10, 550, "Walaa@gmail.com");

       Console.ReadLine();  
    }
}