using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session04
{
    internal class ExpressShipment:Shipment, ITrackable, IInsurable
    {
		private decimal extraFee;

       

        public decimal ExtraFee
        {
			get { return extraFee; }
			set { 
				if(value>=0)
					extraFee= value;
				}
		}
        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee,decimal extraFee) : base(trackingCode, description, weight, deliveryFee)
        {
            ExtraFee = extraFee;
        }

        public override decimal EstimatedCost()=>   DeliveryFee + (Weight * 5)+extraFee;

        public override void PrintShipment()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Extra Fee     : {ExtraFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost()} EGP");
        }

        public decimal CaluclateInsurace()
        {
            return 0.08m*EstimatedCost();
        }

        public string GetTrackingStatus()
        {
            return "out for Delivery";
        }
    }
}
