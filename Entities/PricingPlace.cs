using System;

namespace SigortaProje.Entities
{
    public class PricingPlace
    {
        public int PricingPlaceId { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public bool IsFeature{ get; set; } 
    }
}
