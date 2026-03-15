using System;
using System.Collections.Generic;

namespace MovieTicketBookingSystem
{

    #region Part 1 
    /*
    Q1 : What is an interface in C#?

    An interface is a contract that defines a set of methods or properties
    that a class must implement.

    Benefits of using interfaces:

    1) Loose Coupling
       The system depends on abstractions instead of concrete classes.

    2) Polymorphism
       Different classes can be treated the same if they implement the same interface.

    3) Flexibility and Extensibility
       New implementations can be added without modifying existing code.


    Q2 :

    a) Problem:
    Both interfaces contain a method with the same name (Greet).
    The class currently implements one method that satisfies both interfaces.

    b) Solution:
    Use Explicit Interface Implementation.

    Example:

    class Translator : IEnglishSpeaker, IArabicSpeaker
    {
        void IEnglishSpeaker.Greet()
        {
            Console.WriteLine("Hello");
        }

        void IArabicSpeaker.Greet()
        {
            Console.WriteLine("Ahlan");
        }
    }

    This technique is called Explicit Interface Implementation.


    c) Can we call translator.Greet() directly?

    No.

    Because the methods are implemented explicitly.

    We must cast the object:

    IEnglishSpeaker eng = new Translator();
    eng.Greet();

    IArabicSpeaker ar = new Translator();
    ar.Greet();


    Q3 : Shallow Copy vs Deep Copy

    Shallow Copy:
    Copies the object but keeps references to the same referenced objects.

    Deep Copy:
    Copies the object and also creates copies of referenced objects.

    When to use each:

    Shallow Copy:
    When the object contains only value types.

    Deep Copy:
    When the object contains reference types.

    Risk of Shallow Copy:
    If the object has reference-type fields,
    changing the copied object's reference data will affect the original.


    Q4 : Output Explanation

    Original object:
    Title = Dev
    Department Name = IT

    After ShallowCopy:
    e2.Title = "QA"
    e2.Dept.Name = "Testing"

    Title is a value copy so only e2 changes.

    Dept is a reference copy so both objects share the same department.

    Output:

    Dev - Testing
    QA - Testing

    */
    #endregion



    #region Interfaces

    public interface IPrintable
    {
        void Print();
    }

    public interface IBookable
    {
        bool Book();
        bool Cancel();
    }

    #endregion



    #region Ticket Base Class

    public abstract class Ticket : IPrintable, IBookable, ICloneable
    {
        static int Counter = 1;

        public int TicketId { get; set; }
        public string MovieName { get; set; }
        public decimal Price { get; set; }

        public bool IsBooked { get; set; }

        public decimal PriceAfterTax => Price * 1.14m;

        public Ticket(string movie, decimal price)
        {
            TicketId = Counter++;
            MovieName = movie;
            Price = price;
        }

        public bool Book()
        {
            if (IsBooked)
                return false;

            IsBooked = true;
            return true;
        }

        public bool Cancel()
        {
            if (!IsBooked)
                return false;

            IsBooked = false;
            return true;
        }

        public abstract void Print();

        public abstract object Clone();

    }

    #endregion



    #region StandardTicket

    public class StandardTicket : Ticket
    {
        public string Seat { get; set; }

        public StandardTicket(string movie, decimal price, string seat)
            : base(movie, price)
        {
            Seat = seat;
        }

        public override void Print()
        {
            Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | Standard | Seat: {Seat} | Price: {Price} | After Tax: {PriceAfterTax} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public override object Clone()
        {
            return new StandardTicket(MovieName, Price, Seat);
        }
    }

    #endregion



    #region VIPTicket

    public class VIPTicket : Ticket
    {
        public bool LoungeAccess { get; set; }
        public decimal ServiceFee { get; set; }

        public VIPTicket(string movie, decimal price, bool lounge, decimal fee)
            : base(movie, price)
        {
            LoungeAccess = lounge;
            ServiceFee = fee;
        }

        public override void Print()
        {
            Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | VIP | Lounge: {(LoungeAccess ? "Yes" : "No")} | Fee: {ServiceFee} | Price: {Price} | After Tax: {PriceAfterTax} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public override object Clone()
        {
            return new VIPTicket(MovieName, Price, LoungeAccess, ServiceFee);
        }
    }

    #endregion



    #region IMAXTicket

    public class IMAXTicket : Ticket
    {
        public bool Is3D { get; set; }

        public IMAXTicket(string movie, decimal price, bool is3D)
            : base(movie, price)
        {
            Is3D = is3D;
        }

        public override void Print()
        {
            Console.WriteLine($"[Ticket #{TicketId}] {MovieName} | IMAX | 3D: {(Is3D ? "Yes" : "No")} | Price: {Price} | After Tax: {PriceAfterTax} | Booked: {(IsBooked ? "Yes" : "No")}");
        }

        public override object Clone()
        {
            return new IMAXTicket(MovieName, Price, Is3D);
        }
    }

    #endregion



    #region Cinema

    public class Cinema
    {
        List<Ticket> tickets = new List<Ticket>();

        public void Open()
        {
            Console.WriteLine("=== Cinema Opened ===");
        }

        public void Close()
        {
            Console.WriteLine("=== Cinema Closed ===");
        }

        public void AddTicket(Ticket t)
        {
            tickets.Add(t);
        }

        public void PrintAllTickets()
        {
            Console.WriteLine("\n--- All Tickets ---");

            foreach (var t in tickets)
                t.Print();
        }

    }

    #endregion



    #region BookingHelper

    public static class BookingHelper
    {
        public static void PrintAll(IPrintable[] items)
        {
            Console.WriteLine("\n--- BookingHelper.PrintAll ---");

            foreach (var item in items)
                item.Print();
        }
    }

    #endregion



    #region Program

    class Program
    {
        static void Main()
        {

            Cinema cinema = new Cinema();
            cinema.Open();

            StandardTicket t1 = new StandardTicket("Inception", 80, "A5");
            VIPTicket t2 = new VIPTicket("Avengers", 200, true, 50);
            IMAXTicket t3 = new IMAXTicket("Dune", 130, true);

            t1.Book();
            t2.Book();
            t3.Book();

            cinema.AddTicket(t1);
            cinema.AddTicket(t2);
            cinema.AddTicket(t3);

            cinema.PrintAllTickets();

            Console.WriteLine("\n--- Clone Test ---");

            VIPTicket clone = (VIPTicket)t2.Clone();
            clone.MovieName = "Interstellar";

            Console.Write("Original : ");
            t2.Print();

            Console.Write("Clone    : ");
            clone.Print();

            Console.WriteLine("\n--- After Cancellation ---");

            t1.Cancel();
            t1.Print();

            BookingHelper.PrintAll(new IPrintable[] { t1, t2, t3 });

            cinema.Close();
        }
    }

    #endregion

}