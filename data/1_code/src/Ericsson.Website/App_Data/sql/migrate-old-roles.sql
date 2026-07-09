/****** Script for SelectTopNRows command from SSMS  ******/

declare @totalOldRoles int;
  SELECT
     @totalOldRoles=Count(*)
  FROM [dbo].[tblSynchedUserRole]
print 'total old roles ' + Cast(@totalOldRoles as varchar)

declare @totalRoles int;
  SELECT
      @totalRoles = Count(*)
  FROM [dbo].[AspNetRoles]

  print 'total roles before insert' + Cast(@totalRoles as varchar)
-- the older version of cms using different user and roles table from the new version which using microsoft identity library to store users and roles
-- due to this reason, we can't get all the older roles to display, then we need to migrate all that roles to new table
insert into 
   [dbo].[AspNetRoles]
   ( Id, [Name],[NormalizedName]) 
(SELECT NEWID(), [RoleName], UPPER(RoleName)
  FROM [dbo].[tblSynchedUserRole]
  where not exists (select 1 from [dbo].[AspNetRoles]  where Name = RoleName  ))

  SELECT
      @totalRoles = Count(*)
  FROM [dbo].[AspNetRoles]

  print 'total roles after insert ' + Cast(@totalRoles as varchar)