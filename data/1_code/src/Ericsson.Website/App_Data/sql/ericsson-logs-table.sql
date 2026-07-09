CREATE TABLE [eri].[EricssonLogs](
	[Id] [bigint] IDENTITY(1,1) NOT NULL,
	[ContentId] [int] NULL,
	[Type] [nvarchar](50) NULL,
	[LogData] [nvarchar](max) NULL,
	[Message] [nvarchar](max) NULL,
	[CreatedAtUtc] [datetime] NULL
) ON [PRIMARY] TEXTIMAGE_ON [PRIMARY]