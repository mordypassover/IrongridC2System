# project Irongrid 

this project handeles Units Assets AssetLiveStatuses 
the database *Irongrid* is created via seed_database(1).sql file.
the Units and Assets data is seeded with same seed_database(1).sql file.
the produser dserializes and resrializez the json file into FieldReports and
 produses them to kafka each with its one topic.
 the consumer subscribes and to both topics and on a while true loop 
 consumes both and deserialises to FieldReport. 
 then the consumer service takes evry FieldReport and checks, if id is alredy in db, it is removed.
  then the new AssetLiveStatuses is created and added.


## the database is named Irongrid!