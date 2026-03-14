using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Task2
{
    public interface ITechFactory
    {
        ILaptop CreateLaptop();
        INetbook CreateNetbook();
        IEBook CreateEBook();
        ISmartphone CreateSmartphone();
    }

    public class IPhoneFactory : ITechFactory
    {
        public ILaptop CreateLaptop() => new IPhoneLaptop();
        public INetbook CreateNetbook() => new IPhoneNetbook();
        public IEBook CreateEBook() => new IPhoneEBook();
        public ISmartphone CreateSmartphone() => new IPhoneSmartphone();
    }

    public class XiaomiFactory : ITechFactory
    {
        public ILaptop CreateLaptop() => new XiaomiLaptop();
        public INetbook CreateNetbook() => new XiaomiNetbook();
        public IEBook CreateEBook() => new XiaomiEBook();
        public ISmartphone CreateSmartphone() => new XiaomiSmartphone();
    }

    public class GalaxyFactory : ITechFactory
    {
        public ILaptop CreateLaptop() => new GalaxyLaptop();
        public INetbook CreateNetbook() => new GalaxyNetbook();
        public IEBook CreateEBook() => new GalaxyEBook();
        public ISmartphone CreateSmartphone() => new GalaxySmartphone();
    }
}
