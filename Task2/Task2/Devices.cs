using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2
{
    public interface ILaptop { void ShowDetails(); }
    public interface INetbook { void ShowDetails(); }
    public interface IEBook { void ShowDetails(); }
    public interface ISmartphone { void ShowDetails(); }

    public class IPhoneLaptop : ILaptop
    {
        public void ShowDetails() => Console.WriteLine("Ноутбук: IPhone MacBook");
    }
    public class IPhoneNetbook : INetbook
    {
        public void ShowDetails() => Console.WriteLine("Нетбук: IPhone AirBook");
    }
    public class IPhoneEBook : IEBook
    {
        public void ShowDetails() => Console.WriteLine("Електронна книга: IPhone iRead");
    }
    public class IPhoneSmartphone : ISmartphone
    {
        public void ShowDetails() => Console.WriteLine("Смартфон: IPhone 15 Pro");
    }
    public class XiaomiLaptop : ILaptop
    {
        public void ShowDetails() => Console.WriteLine("Ноутбук: Xiaomi MiBook Pro");
    }
    public class XiaomiNetbook : INetbook
    {
        public void ShowDetails() => Console.WriteLine("Нетбук: Xiaomi MiNetbook Air");
    }
    public class XiaomiEBook : IEBook
    {
        public void ShowDetails() => Console.WriteLine("Електронна книга: Xiaomi MiReader");
    }
    public class XiaomiSmartphone : ISmartphone
    {
        public void ShowDetails() => Console.WriteLine("Смартфон: Xiaomi 14 Ultra");
    }

    public class GalaxyLaptop : ILaptop
    {
        public void ShowDetails() => Console.WriteLine("Ноутбук: Galaxy Book Pro");
    }
    public class GalaxyNetbook : INetbook
    {
        public void ShowDetails() => Console.WriteLine("Нетбук: Galaxy Book Go");
    }
    public class GalaxyEBook : IEBook
    {
        public void ShowDetails() => Console.WriteLine("Електронна книга: Galaxy Tab Reader");
    }
    public class GalaxySmartphone : ISmartphone
    {
        public void ShowDetails() => Console.WriteLine("Смартфон: Galaxy S24");
    }
}
