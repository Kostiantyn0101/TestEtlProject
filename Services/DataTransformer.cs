using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using TestEtlProject.Models;
using TimeZoneConverter;

namespace TestEtlProject.Services
{
    public class DataTransformer
    {
        private readonly TimeZoneInfo _estZone;

        public DataTransformer()
        {
            _estZone = TZConvert.GetTimeZoneInfo("Eastern Standard Time");
        }

        public void Transform(TaxiTrip trip)
        {
            trip.StoreAndFwdFlag = trip.StoreAndFwdFlag?.Trim() ?? "";

            if (trip.StoreAndFwdFlag.Equals("Y", StringComparison.OrdinalIgnoreCase))
                trip.StoreAndFwdFlag = "Yes";
            else if (trip.StoreAndFwdFlag.Equals("N", StringComparison.OrdinalIgnoreCase))
                trip.StoreAndFwdFlag = "No";

            trip.PickupDatetimeUtc = TimeZoneInfo.ConvertTimeToUtc(trip.PickupDatetime, _estZone);
            trip.DropoffDatetimeUtc = TimeZoneInfo.ConvertTimeToUtc(trip.DropoffDatetime, _estZone);
        }
    }
}
