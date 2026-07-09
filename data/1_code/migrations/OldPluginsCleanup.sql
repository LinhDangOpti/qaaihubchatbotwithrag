DELETE FROM tblScheduledItemLog WHERE fkScheduledItemId IN
  (SELECT pkID FROM tblScheduledItem WHERE TypeName LIKE '%Corporate.Web%')

DELETE FROM tblScheduledItem WHERE TypeName LIKE '%Corporate.Web%'

DELETE FROM tblBigTableIdentity WHERE StoreName LIKE '%Corporate.Web%'

DELETE FROM tblPlugin WHERE TypeName LIKE '%Corporate.Web%'