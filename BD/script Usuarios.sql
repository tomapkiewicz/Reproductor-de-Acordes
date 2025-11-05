 
-- =============================================
-- Author:	 Tom Apkiewicz
-- Create date: 08-11-2014
-- Description:	Script para crear la Base de datos de Reproductor de Acordes
-- =============================================

USE [master]
GO

/****** Object:  StoredProcedure [dbo].[Restaurar_campo]    Script Date: 08/11/2014 15:57:37 ******/
SET ANSI_NULLS ON
GO

SET QUOTED_IDENTIFIER ON
GO

ALTER procedure [dbo].[Restaurar_campo] @ruta varchar(255),@rutaMDF varchar(255)
as 
begin
  declare @rutaDeMDF varchar(255) = @rutaMDF+'campo.mdf' 
  declare @rutaLDF varchar(255) =@rutaMDF +'Campo_log.ldf'

ALTER DATABASE [campo] SET SINGLE_USER WITH ROLLBACK IMMEDIATE
RESTORE DATABASE [campo] FROM 
DISK = @ruta WITH  FILE = 1,  
MOVE N'campo' TO @rutaDeMDF ,
MOVE N'campo_log' TO @rutaLdf,
 RECOVERY,  NOUNLOAD,  REPLACE,  STATS = 5
ALTER DATABASE [campo] SET MULTI_USER WITH ROLLBACK IMMEDIATE

end

 
use campo 
go

CREATE USER [Aplicacion] FOR LOGIN [Aplicacion] WITH DEFAULT_SCHEMA=[dbo]
GO

 
USE [campo]
GO
 
/****** Object:  User [Aplicacion]    Script Date: 08/11/2014 16:39:34 ******/
CREATE USER [Aplicacion] FOR LOGIN [Aplicacion] WITH DEFAULT_SCHEMA=[dbo]
GO
/****** Object:  StoredProcedure [dbo].[Acorde_Alta]    Script Date: 08/11/2014 16:39:34 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
   
USE [campo]
GO
/****** Object:  User [tom]    Script Date: 17/11/2014 22:55:05 ******/
CREATE USER [tom] FOR LOGIN [tom] WITH DEFAULT_SCHEMA=[dbo]
GO
/****** Object:  User [Aplicacion]    Script Date: 17/11/2014 22:55:05 ******/
CREATE USER [Aplicacion] FOR LOGIN [Aplicacion] WITH DEFAULT_SCHEMA=[dbo]
GO
/****** Object:  StoredProcedure [dbo].[Acorde_Alta]    Script Date: 17/11/2014 22:55:05 ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
