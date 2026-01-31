-- parkenDB--
CREATE DATABASE parkenDB;
GO

USE parkenDB;
GO



CREATE TABLE [dbo]. [Park](
[id] [int] NOT NULL,
[naam] [nvarchar] (200) NOT NULL,
[locatie] [nvarchar] (200) NOT NULL,
CONSTRAINT [PK_Park] PRIMARY KEY CLUSTERED ([id] ASC))
Go



CREATE TABLE [dbo]. [Faciliteit](
[id] [int] NOT NULL,
[beschrijving] [nvarchar] (200) NOT NULL,
CONSTRAINT [PK_Faciliteit] PRIMARY KEY CLUSTERED ([id] ASC))
Go




CREATE TABLE [dbo]. [Park_Faciliteit](
[park_id] [int]  NOT NULL,
[faciliteit_id] [int] NOT NULL,
CONSTRAINT [PK_Park_Faciliteit] PRIMARY KEY CLUSTERED ([park_id] ASC , [faciliteit_id] ASC))

ALTER TABLE [dbo]. [Park_Faciliteit] WITH CHECK ADD CONSTRAINT [FK_ParkFaciliteit_Park] FOREIGN KEY([Park_id])
REFERENCES [dbo]. [Park] ([id])
ALTER TABLE [dbo]. [Park_Faciliteit] CHECK CONSTRAINT [FK_ParkFaciliteit_Park]

ALTER TABLE [dbo]. [Park_Faciliteit] WITH CHECK ADD CONSTRAINT [FK_ParkFaciliteit_Faciliteit] FOREIGN KEY([faciliteit_id])
REFERENCES [dbo]. [Faciliteit] ([id])
ALTER TABLE [dbo]. [Park_Faciliteit] CHECK CONSTRAINT [FK_ParkFaciliteit_Faciliteit]
Go






CREATE TABLE [dbo]. [Huis](
[id] [int] NOT NULL,
[straatNaam] [nvarchar] (200) NOT NULL,
[nr] [nvarchar] (10) NOT NULL,
[isActief] [bit] NOT NULL,
[capaciteit] [int] NOT NULL,
[park_id] [int]  NOT NULL,
CONSTRAINT [PK_Huis] PRIMARY KEY CLUSTERED ([id] ASC))

ALTER TABLE [dbo]. [Huis] WITH CHECK ADD CONSTRAINT [FK_Huis_Park] FOREIGN KEY([Park_id])
REFERENCES [dbo]. [Park] ([id])
ALTER TABLE [dbo]. [Huis] CHECK CONSTRAINT [FK_Huis_Park]
Go






CREATE TABLE [dbo]. [Klant](
[id] [int] NOT NULL,
[naam] [nvarchar] (200) NOT NULL,
[adres] [nvarchar] (200) NOT NULL,
CONSTRAINT [PK_Klant] PRIMARY KEY CLUSTERED ([id] ASC))
Go







CREATE TABLE [dbo]. [Reservatie](
[id] [int] IDENTITY (1,1) NOT NULL,
[start_reservatie] [date] NOT NULL,
[end_reservatie] [date] NOT NULL,
[isGeafcteerd] [bit] NOT NULL,
[klant_id] [int] NOT NULL,
[huis_id] [int]  NOT NULL,
CONSTRAINT [PK_Reservatie] PRIMARY KEY NONCLUSTERED ([id]))

ALTER TABLE [dbo]. [Reservatie] WITH CHECK ADD CONSTRAINT [FK_Reservatie_Klant] FOREIGN KEY([klant_id])
REFERENCES [dbo]. [Klant] ([id]);
ALTER TABLE [dbo]. [Reservatie] CHECK CONSTRAINT [FK_Reservatie_Klant];

ALTER TABLE [dbo]. [Reservatie] WITH CHECK ADD CONSTRAINT [FK_Reservatie_Huis] FOREIGN KEY([huis_id])
REFERENCES [dbo]. [Huis] ([id])
ALTER TABLE [dbo]. [Reservatie] CHECK CONSTRAINT [FK_Reservatie_Huis]
Go




