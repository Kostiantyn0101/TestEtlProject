## Program console result:
**Console Output:**
Reading and transforming data...
Saving 111 duplicates to file...
Bulk inserting 29889 records to SQL Server...
ETL Process finished successfully!
Total processed: 30000
Valid: 29889, Duplicates: 111
_________________________________


If the file is very huge need to save to DB by package probably 10k rows and clear validRecords and duplicates to save memory.

Database Verification:
select COUNT(*) from TaxiTrips; 
Result: 29889
Screenshot of the database table with records attached in the project folder.

Db query is inside the code file, you can find it in the initDB.sql file attached in the project folder.