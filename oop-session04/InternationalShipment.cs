using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session04
{
    internal class InternationalShipment:Shipment, ITrackable, IInsurable
    {
		private string destinationCountry;

		public string DestinationCountry
        {
			get { return destinationCountry; }
			set {if(!(string.IsNullOrEmpty(value)&&string.IsNullOrWhiteSpace(value))) 
				destinationCountry = value; }
		}

		decimal customsFee;

       

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                    customsFee = value;
            }
        }
        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, string destinationCountry, decimal customFee) : base(trackingCode, description, weight, deliveryFee)
        {
            CustomsFee= customFee;
            DestinationCountry = destinationCountry;

        }

        public override decimal EstimatedCost()=> DeliveryFee + (Weight * 5) + CustomsFee;

        public override void PrintShipment()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Destination Country   : {DestinationCountry}");
            Console.WriteLine($"Weight        : {Weight} KG");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Customs Fee   : {CustomsFee} EGP");
            Console.WriteLine($"Estimated Cost: {EstimatedCost()} EGP");
        }
       public virtual void GenerateCustomsReport()
        {
            Console.WriteLine("i am a GenerateCustomsReport at base");
        }

        public string GetTrackingStatus()
        {
            return "has been Delivery";
        }

        public decimal CaluclateInsurace()
        {
            return 0.12m * EstimatedCost();
        }
    }
}
