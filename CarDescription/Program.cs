using System;

namespace CarDescription
{
    public enum CarType
    {
        Tesla,
        BMW,
        Toyota
    }

    public interface ICar
    {
        string GetDescription();
    }

    public interface IElectric { }
    public interface IMechanical { }

    public interface IAutomatic { }
    public interface IManual { }

    public static class CarUtils
    {
        public static string GetSeatsFormatted(int seats)
        {
            if (seats % 10 == 1 && seats % 100 != 11)
                return $"{seats} место";
            else if (seats % 10 >= 2 && seats % 10 <= 4 && (seats % 100 < 10 || seats % 100 >= 20))
                return $"{seats} места";
            else
                return $"{seats} мест";
        }
    }

    public abstract class ACar : ICar
    {
        public string BrandName { get; protected set; }
        public int SeatsCnt { get; protected set; }
        public string AuxiliaryInfo { get; protected set; }

        protected ACar(string brand, int seats, string auxInfo = "")
        {
            BrandName = brand;
            SeatsCnt = seats;
            AuxiliaryInfo = auxInfo;
        }

        public abstract string EngineType();
        public abstract string TransmissionType();

        public virtual string GetDescription()
        {
            return $"{BrandName}: {EngineType()}, {TransmissionType()}, {CarUtils.GetSeatsFormatted(SeatsCnt)}, {AuxiliaryInfo}";
        }
    }

    public abstract class AutomaticCar : ACar, IAutomatic
    {
        protected AutomaticCar(string brand, int seats, string auxInfo = "")
            : base(brand, seats, auxInfo) {}

        public override string TransmissionType()
        {
            return "автоматическая коробка передач";
        }
    }

    public abstract class ManualCar : ACar, IManual
    {
        protected ManualCar(string brand, int seats, string auxInfo = "")
            : base(brand, seats, auxInfo) {}

        public override string TransmissionType()
        {
            return "механическая коробка передач";
        }
    }

    public class Tesla : AutomaticCar, IElectric
    {
        public Tesla() : base("Tesla", 5, "Андроид на борту") { }

        public override string EngineType()
        {
            return "электрический двигатель";
        }
    }

    public class BMW : AutomaticCar, IMechanical
    {
        public BMW() : base("BMW", 5) { }

        public override string EngineType()
        {
            return "механический двигатель";
        }
    }

    public class Toyota : ManualCar, IMechanical
    {
        public Toyota() : base("Toyota", 4) { }

        public override string EngineType()
        {
            return "механический двигатель";
        }
    }

    public static class CarFactory
    {
        public static ICar CreateCar(CarType type)
        {
            return type switch
            {
                CarType.Tesla => new Tesla(),
                CarType.BMW => new BMW(),
                CarType.Toyota => new Toyota(),
                _ => throw new ArgumentException("Unknown car type"),
            };
        }
    }

    class Program
    {
        static void Main()
        {
            while (true)
            {
                Console.WriteLine("Введите марку автомобиля или done для остановки ввода:");
                string input = Console.ReadLine();

                if (input is null || input.ToLower() == "done")
                    break;

                if (Enum.TryParse(input, true, out CarType carType))
                {
                    ICar car = CarFactory.CreateCar(carType);
                    Console.WriteLine(car.GetDescription());
                }
                else
                {
                    Console.WriteLine("Неизвестная марка авто");
                }
            }
        }
    }
}
