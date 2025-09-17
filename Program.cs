public class Program
{
    public static void Main(string[] args)
    {
        Console.WriteLine("Enter Customer ID:");
        int customerID = Convert.ToInt32(Console.ReadLine());
        Console.WriteLine("Enter Customer Name:");
        string customerName = Console.ReadLine();
        Console.WriteLine("Enter Customer kwH:");
        double customerWattage = Convert.ToDouble(Console.ReadLine());
        double bill = EBill.BillCalculator(customerWattage);

        Console.WriteLine($"ID: {customerID}");
        Console.WriteLine($"Name: {customerName}");
        Console.WriteLine($"Usage: {customerWattage} kwH");
        Console.WriteLine($"{bill:C}");

    }

    
}

public class EBill
{
    
    public static double BillCalculator(double x)
    {
        double totalBill;
        if (x > 199)
        {
            totalBill = 199 * 1.20;
            x -= 199;
        }
        else
        {
            totalBill = x * 1.20;
            return totalBill;
        }
        if (x > 199)
        {
            totalBill += 199 * 1.50;
            x -= 199;
        }
        else
        {
            totalBill += x * 1.50;
            return totalBill;
        }
        if (x > 199)
        {
            totalBill += 199 * 1.80;
            x -= 199;
        }
        else
        {
            totalBill += x * 1.80;
            return totalBill;
        }
        totalBill += x * 2.00;
        if (totalBill > 400)
        {
            double surcharge = totalBill * .15;
            totalBill += surcharge;
        }
        return totalBill;
    }
}

