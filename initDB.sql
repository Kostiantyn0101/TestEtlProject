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