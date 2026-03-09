CREATE TABLE TaxiTrips (
    tpep_pickup_datetime DATETIME2,
    tpep_dropoff_datetime DATETIME2,
    passenger_count INT,
    trip_distance DECIMAL(18, 4),
    store_and_fwd_flag VARCHAR(10),
    PULocationID INT,
    DOLocationID INT,
    fare_amount DECIMAL(18, 2),
    tip_amount DECIMAL(18, 2)
);
-- insert indexes for faster queries
--avg tip location
CREATE INDEX IX_TaxiTrips_PULocationId_Tip ON TaxiTrips (PULocationID) INCLUDE (tip_amount);

--top 100 distance
CREATE INDEX IX_TaxiTrips_TripDistance ON TaxiTrips (trip_distance DESC);

--top 100 time (diff between dropoff and pickup)
CREATE INDEX IX_TaxiTrips_Dates ON TaxiTrips (tpep_pickup_datetime, tpep_dropoff_datetime);


--avg tip location
SELECT TOP 1 PULocationID, AVG(tip_amount) as AvgTip
FROM TaxiTrips
GROUP BY PULocationID
ORDER BY AvgTip DESC;

--top 100 distance
SELECT TOP 100 * FROM TaxiTrips 
ORDER BY trip_distance DESC;

--top 100 time (diff between dropoff and pickup)
SELECT TOP 100 *, DATEDIFF(second, tpep_pickup_datetime, tpep_dropoff_datetime) as DurationSeconds
FROM TaxiTrips
ORDER BY DurationSeconds DESC;