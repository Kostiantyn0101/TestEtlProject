using CsvHelper.Configuration.Attributes;

namespace TestEtlProject.Models
{
    public class TaxiTrip
    {
        [Name("tpep_pickup_datetime")]
        public DateTime PickupDatetime { get; set; }

        [Name("tpep_dropoff_datetime")]
        public DateTime DropoffDatetime { get; set; }

        [Name("passenger_count")]
        [Optional] 
        public int? PassengerCount { get; set; }  // Thought about 0 as a valid value, but it can be a data error, so I prefer to use nullable int

        [Name("trip_distance")]
        public float TripDistance { get; set; }

        [Name("store_and_fwd_flag")]
        public string StoreAndFwdFlag { get; set; }

        [Name("PULocationID")]
        public int PULocationId { get; set; }

        [Name("DOLocationID")]
        public int DOLocationId { get; set; }

        [Name("fare_amount")]
        public decimal FareAmount { get; set; }

        [Name("tip_amount")]
        public decimal TipAmount { get; set; }

        [Ignore]
        public DateTime PickupDatetimeUtc { get; set; }

        [Ignore]
        public DateTime DropoffDatetimeUtc { get; set; }
    }
}
