using System;
using System.Collections.Generic;
using System.Text;

namespace _17March
{
    class Vehcile
    {
        private string make;
        private int model;
        private int registrationNum;
        private string fuelType;
        private double engineSize;
        private int load;

        public Vehcile()
        {
        }
        public Vehcile(string make, int model, int registrationNum, string fuelType, double engineSize, int load)
        {
            this.make = make;
            this.model = model;
            this.registrationNum = registrationNum;
            this.fuelType = fuelType;
            this.engineSize = engineSize;
            this.load = load;
        }
        public string Make
        {
            get
            { return make; }
            set
            { make = value; }
        }
        public int Model
        {
            get
            {
                return model;
            }
            set
            {
                model = (value >= 1900 && value <= 2016) ? value : 2016;
            }
        }
        public int RegistrationNum
        {
            get
            {
                return registrationNum;
            }
            set
            {
                registrationNum = value;
            }
        }
        public string FuelType
        {
            get
            {
                return fuelType;
            }
            set
            {
                fuelType = value;
            }
        }
        public double EngineSize
        {
            get
            {
                return engineSize;
            }
            set
            {
                engineSize = value;
            }
        }
        public int Load
        {
            get
            {
                return load;
            }
            set
            {
                load = value;
            }
        }
        public string BuildString()
        {
            return "Make: " + make + " Model: " + model + "\nRegistration Number: " + registrationNum + "\nFuel Type: " + fuelType + "\nEngine Size: " + engineSize + "\nLoad: " + load;
        }
    }
}