using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;

namespace oop_session04
{
    internal class StandardShipment : Shipment,ITrackable,IInsurable
    {
        
        
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee) : base(trackingCode, description, weight, deliveryFee)
        {
        }

        public decimal CaluclateInsurace()
        {
            return 0.05m*EstimatedCost();
        }

       

        public string GetTrackingStatus()
        {
            return "Ready";
        }

        public override decimal EstimatedCost() => DeliveryFee + (Weight * 5);
        public override void PrintShipment()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight}  KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee}  EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost()}  EGP");
        }
    }
}
