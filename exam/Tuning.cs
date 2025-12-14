using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace exam
{
    internal class Tuning
    {
        public int HorsePower {  get; set; }
        public int Torque { get; set; }
        public int TopSpeed { get; set; }
        public double Acceleration {  get; set; }
        public double Weight { get; set; }
        public string Wheels  { get; set; }
        public string BodyKit { get; set; }
        public double TurboBoost { get; set; }
        public int TurboStage { get; set; }
        public string ExhaustType { get; set; }
        public int Stage { get; set; }


        public Tuning() 
        {
            HorsePower = 0;
            Torque = 0;
            TopSpeed = 0;
            Acceleration = 0;
            Weight = 0;
            Wheels = "Unspecified";
            BodyKit = "Unspecified";
            TurboBoost = 0;
            TurboStage = 0;
            ExhaustType = "Unspecified";
        }
        public Tuning(int horsePower, int torque, int topSpeed, double acceleration, double weight, 
                        string wheels, string bodyKit, double turboBoost, int turboStage, string exhaustType)
        {
            HorsePower = horsePower;
            Torque = torque;
            TopSpeed = topSpeed;
            Acceleration = acceleration;
            Weight = weight;
            Wheels = wheels;
            BodyKit = bodyKit;
            TurboBoost = turboBoost;
            TurboStage = turboStage;
            ExhaustType = exhaustType;
        }





        public void Menu()
        {
            int choice = 0;
            do
            {
                Console.WriteLine("Menu \n1. Show car specs \n2. Upgrade \n3. Save \n4. Exit\n\n");
                choice = Convert.ToInt32(Console.ReadLine());
                switch (choice)
                {
                    case 1:
                        Console.WriteLine($"\nHorsepower: {HorsePower} \nTorque: {Torque} \nTop speed: {TopSpeed} " +
                            $"\n0-100: {Acceleration} \nWheels: {Wheels} \nBody kit: {BodyKit} \nTurbo boost: {TurboBoost} " +
                            $"\nTurbo stage: {TurboStage} \nExhaust: {ExhaustType}\n");
                        break;
                    case 2:
                        UpgradeCar();
                        break;
                    case 3:
                        Save();
                        break;
                }
            }
            while (choice != 4);

        }

        void UpgradeCar()
        {
            Console.WriteLine("Upgrades \n1. Stage \n2. Wheels\n");
            int choice = Convert.ToInt32(Console.ReadLine());
            switch (choice)
            {
                case 1:
                    Console.WriteLine("\n1. Stage 1" +
                        "\n2. Stage 2" +
                        "\n3. Stage 3\n");
                    Stage = Convert.ToInt32(Console.ReadLine());
                    if (Stage == 1)
                    {
                        HorsePower = (int)Math.Round(HorsePower * 1.1);
                        Torque = (int)Math.Round(Torque * 1.1);

                    }
                    else if (Stage == 2)
                    {
                        HorsePower = (int)Math.Round(HorsePower * 1.3);
                        Torque = (int)Math.Round(Torque * 1.1);
                        ExhaustType = "Sport";
                        Acceleration = Acceleration - 0.5;
                        TurboBoost = TurboBoost + 0.3;
                    }
                    else if (Stage == 3)
                    {
                        HorsePower = (int)Math.Round(HorsePower * 1.6);
                        Torque = (int)Math.Round(Torque * 1.3);
                        ExhaustType = "Straight Pipe";
                        Acceleration = Acceleration - 1.2;
                        TurboBoost = TurboBoost + 1;
                        Weight = Weight - 1;
                    }
                    break;

                case 2:
                    Console.Write("Enter new wheels: ");
                    Wheels = Console.ReadLine();
                    break;
            }
        }
        void Save()
        {
            string path = "./Tuning.txt";
            using (FileStream stream = new FileStream(path
                                , FileMode.OpenOrCreate
                                , FileAccess.Write
                                , FileShare.None))
            {
                using (StreamWriter writer = new StreamWriter(stream))
                {
                    writer.Write($"Horsepower: {HorsePower} \nTorque: {Torque} \nTop speed: {TopSpeed} " +
                        $"\n0-100: {Acceleration} \nWheels: {Wheels} \nBody kit: {BodyKit} \nTurbo boost: {TurboBoost} " +
                        $"\nTurbo stage: {TurboStage} \nExhaust: {ExhaustType}");
                }
            }
        }

        public override string ToString()
        {
            return ($"Horsepower: {HorsePower} \nTorque: {Torque} \nTop speed: {TopSpeed} " +
                        $"\n0-100: {Acceleration} \nWheels: {Wheels} \nBody kit: {BodyKit} \nTurbo boost: {TurboBoost} " +
                        $"\nTurbo stage: {TurboStage} \nExhaust: {ExhaustType}");
        }


    }
}
