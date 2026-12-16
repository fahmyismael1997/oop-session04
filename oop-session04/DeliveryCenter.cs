using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session04
{
    internal class DeliveryCenter
    {

        //public Driver Driver {  get; set; }
        private string centerName;

        public string CenterName
        {
            get { return centerName; }
            set {
                if (!string.IsNullOrWhiteSpace(value))
                
                    centerName = value;
                
                 }
        }

        private Shipment[] shipments;

        public DeliveryCenter()
        {
            shipments = new Shipment[20];
        }


        public Shipment this[int index]
        {
            get
            {
                if (shipments != null && index >= 0 && index < shipments.Length)
                    return shipments[index];

                return default;
            }
            set
            {
                if (shipments != null && index >= 0 && index < shipments.Length)
                    shipments[index] = value;
            }
        }


        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipments.Length; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }

                return default;
            }
        }


        public bool AddShipment(Shipment shipment)
        {
            if (shipments == null)
                shipments = new Shipment[20];

            if (string.IsNullOrWhiteSpace(shipment.TrackingCode))
                return false;

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i]==null|| string.IsNullOrWhiteSpace(shipments[i].TrackingCode))
                {
                    shipments[i] = shipment;
                    return true;
                }
            }

            return false;

            
        }
        public void PrintAllShipment()
        {
            Console.WriteLine("=============================================");
            Console.WriteLine($"Delivery center  :  {centerName}");
            Console.WriteLine("=============================================\n\n");

            //Console.WriteLine($"Driver Name : {Driver.FullName}\n\n");

            foreach (Shipment shipment  in shipments)
            {
                if (shipment==null)
                {
                    return;
                }
                
                shipment.PrintShipment();
                Console.WriteLine("\n-----------------------------------------------");

            }

        }

        public bool RemoveShipment(string TrackingCode)
        {

            if (shipments == null || string.IsNullOrWhiteSpace(TrackingCode))
            {
                return false;
            }

            for (int i = 0; i <shipments?.Length; i++)
            {
              
                if (shipments!=null&& shipments[i].TrackingCode==TrackingCode)
                {
                    shipments[i] = null;
                    return true;
                }
                
            }

            return false;
        }
        public void PrintTrackingStatuses()
        {
            Console.WriteLine("\nTracking Status\n");
            
            foreach (ITrackable t in shipments)
            {
                if (t == null)
                {
                    return;
                }

                Console.WriteLine($"shipment {((Shipment)t).TrackingCode} is {t.GetTrackingStatus()}"); 
            }
            Console.WriteLine("==================================================");

           
        }

        public void PrintCalulateInsurance()
        {
            Console.WriteLine("\nInsurance\n");

            foreach (IInsurable t in shipments)
            {
                if (t==null)
                {
                    return;
                }
                Console.WriteLine($"{((Shipment)t).GetType().Name} Insurance : {t.CaluclateInsurace()}");
            }
            Console.WriteLine("==================================================");
        }
    }
}
