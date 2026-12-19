SET ANSI_NULLS ON
SET QUOTED_IDENTIFIER ON
CREATE TABLE [dbo].[Rams_To_Do7](
	[ID] [int] IDENTITY(1,1) NOT NULL,
	[UserID] [int] NULL,
	[Publish] [int] NULL,
	[CommentCount] [smallint] NULL,
	[TASK_NAME] [nvarchar](100) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	[TASK_DISCRIPTION] [nvarchar](100) COLLATE SQL_Latin1_General_CP1_CI_AS NULL,
	[START_TIME] [datetime] NULL,
	[END_TIME] [datetime] NULL,
	[STATUS] [nvarchar](100) COLLATE SQL_Latin1_General_CP1_CI_AS NULL
) ON [PRIMARY]

SET IDENTITY_INSERT [dbo].[Rams_To_Do7] ON 

INSERT [dbo].[Rams_To_Do7] ([ID], [UserID], [Publish], [CommentCount], [TASK_NAME], [TASK_DISCRIPTION], [START_TIME], [END_TIME], [STATUS]) VALUES (1, 1, 1, 0, N'Learning Python', N'Learning programming language', CAST(N'2019-01-01T00:00:00.000' AS DateTime), CAST(N'2019-05-31T00:00:00.000' AS DateTime), N'Inprogress')
INSERT [dbo].[Rams_To_Do7] ([ID], [UserID], [Publish], [CommentCount], [TASK_NAME], [TASK_DISCRIPTION], [START_TIME], [END_TIME], [STATUS]) VALUES (2, 1, 1, 0, N'lokesh', N'Learning programming language', CAST(N'2019-05-31T00:00:00.000' AS DateTime), CAST(N'2019-05-31T00:00:00.000' AS DateTime), N'Inprogress')
SET IDENTITY_INSERT [dbo].[Rams_To_Do7] OFF
