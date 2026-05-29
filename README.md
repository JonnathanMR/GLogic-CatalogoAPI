Creacion de base de datos

USE [master]
GO
/****** Objeto: Database [CatalogoRopa] Fecha de script: 29/05/2026 06:23:28 p. m. ******/
CREATE DATABASE [CatalogoRopa]
 CONTAINMENT = NONE
 ON  PRIMARY 
( NAME = N'CatalogoRopa', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL17.SQLEXPRESS\MSSQL\DATA\CatalogoRopa.mdf' , SIZE = 8192KB , MAXSIZE = UNLIMITED, FILEGROWTH = 65536KB )
 LOG ON 
( NAME = N'CatalogoRopa_log', FILENAME = N'C:\Program Files\Microsoft SQL Server\MSSQL17.SQLEXPRESS\MSSQL\DATA\CatalogoRopa_log.ldf' , SIZE = 8192KB , MAXSIZE = 2048GB , FILEGROWTH = 65536KB )
 WITH CATALOG_COLLATION = DATABASE_DEFAULT, LEDGER = OFF
GO
ALTER DATABASE [CatalogoRopa] SET COMPATIBILITY_LEVEL = 170
GO
IF (1 = FULLTEXTSERVICEPROPERTY('IsFullTextInstalled'))
begin
EXEC [CatalogoRopa].[dbo].[sp_fulltext_database] @action = 'enable'
end
GO
ALTER DATABASE [CatalogoRopa] SET ANSI_NULL_DEFAULT OFF 
GO
ALTER DATABASE [CatalogoRopa] SET ANSI_NULLS OFF 
GO
ALTER DATABASE [CatalogoRopa] SET ANSI_PADDING OFF 
GO
ALTER DATABASE [CatalogoRopa] SET ANSI_WARNINGS OFF 
GO
ALTER DATABASE [CatalogoRopa] SET ARITHABORT OFF 
GO
ALTER DATABASE [CatalogoRopa] SET AUTO_CLOSE OFF 
GO
ALTER DATABASE [CatalogoRopa] SET AUTO_SHRINK OFF 
GO
ALTER DATABASE [CatalogoRopa] SET AUTO_UPDATE_STATISTICS ON 
GO
ALTER DATABASE [CatalogoRopa] SET CURSOR_CLOSE_ON_COMMIT OFF 
GO
ALTER DATABASE [CatalogoRopa] SET CURSOR_DEFAULT  GLOBAL 
GO
ALTER DATABASE [CatalogoRopa] SET CONCAT_NULL_YIELDS_NULL OFF 
GO
ALTER DATABASE [CatalogoRopa] SET NUMERIC_ROUNDABORT OFF 
GO
ALTER DATABASE [CatalogoRopa] SET QUOTED_IDENTIFIER OFF 
GO
ALTER DATABASE [CatalogoRopa] SET RECURSIVE_TRIGGERS OFF 
GO
ALTER DATABASE [CatalogoRopa] SET  DISABLE_BROKER 
GO
ALTER DATABASE [CatalogoRopa] SET AUTO_UPDATE_STATISTICS_ASYNC OFF 
GO
ALTER DATABASE [CatalogoRopa] SET DATE_CORRELATION_OPTIMIZATION OFF 
GO
ALTER DATABASE [CatalogoRopa] SET TRUSTWORTHY OFF 
GO
ALTER DATABASE [CatalogoRopa] SET ALLOW_SNAPSHOT_ISOLATION OFF 
GO
ALTER DATABASE [CatalogoRopa] SET PARAMETERIZATION SIMPLE 
GO
ALTER DATABASE [CatalogoRopa] SET READ_COMMITTED_SNAPSHOT OFF 
GO
ALTER DATABASE [CatalogoRopa] SET HONOR_BROKER_PRIORITY OFF 
GO
ALTER DATABASE [CatalogoRopa] SET RECOVERY SIMPLE 
GO
ALTER DATABASE [CatalogoRopa] SET  MULTI_USER 
GO
ALTER DATABASE [CatalogoRopa] SET PAGE_VERIFY CHECKSUM  
GO
ALTER DATABASE [CatalogoRopa] SET DB_CHAINING OFF 
GO
ALTER DATABASE [CatalogoRopa] SET FILESTREAM( NON_TRANSACTED_ACCESS = OFF ) 
GO
ALTER DATABASE [CatalogoRopa] SET TARGET_RECOVERY_TIME = 60 SECONDS 
GO
ALTER DATABASE [CatalogoRopa] SET DELAYED_DURABILITY = DISABLED 
GO
ALTER DATABASE [CatalogoRopa] SET OPTIMIZED_LOCKING = OFF 
GO
ALTER DATABASE [CatalogoRopa] SET ACCELERATED_DATABASE_RECOVERY = OFF  
GO
ALTER DATABASE [CatalogoRopa] SET QUERY_STORE = ON
GO
ALTER DATABASE [CatalogoRopa] SET QUERY_STORE (OPERATION_MODE = READ_WRITE, CLEANUP_POLICY = (STALE_QUERY_THRESHOLD_DAYS = 30), DATA_FLUSH_INTERVAL_SECONDS = 900, INTERVAL_LENGTH_MINUTES = 60, MAX_STORAGE_SIZE_MB = 1000, QUERY_CAPTURE_MODE = AUTO, SIZE_BASED_CLEANUP_MODE = AUTO, MAX_PLANS_PER_QUERY = 200, WAIT_STATS_CAPTURE_MODE = ON)
GO
USE [CatalogoRopa]
GO
/****** Objeto: Table [dbo].[categorias] Fecha de script: 29/05/2026 06:23:28 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[categorias](
	[IdCategoria] [int] IDENTITY(1,1) NOT NULL,
	[NombreCategoria] [varchar](100) NULL,
PRIMARY KEY CLUSTERED 
(
	[IdCategoria] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[productos] Fecha de script: 29/05/2026 06:23:28 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[productos](
	[IdProducto] [int] IDENTITY(1,1) NOT NULL,
	[IdSubCategoria] [int] NULL,
	[NombreProducto] [varchar](100) NULL,
	[Precio] [int] NULL,
	[Stock] [int] NULL,
PRIMARY KEY CLUSTERED 
(
	[IdProducto] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
/****** Objeto: Table [dbo].[sub_categorias] Fecha de script: 29/05/2026 06:23:28 p. m. ******/
SET ANSI_NULLS ON
GO
SET QUOTED_IDENTIFIER ON
GO
CREATE TABLE [dbo].[sub_categorias](
	[IdSubCategoria] [int] IDENTITY(1,1) NOT NULL,
	[IdCategoria] [int] NULL,
	[NombreSubCategoria] [varchar](100) NULL,
PRIMARY KEY CLUSTERED 
(
	[IdSubCategoria] ASC
)WITH (PAD_INDEX = OFF, STATISTICS_NORECOMPUTE = OFF, IGNORE_DUP_KEY = OFF, ALLOW_ROW_LOCKS = ON, ALLOW_PAGE_LOCKS = ON, OPTIMIZE_FOR_SEQUENTIAL_KEY = OFF) ON [PRIMARY]
) ON [PRIMARY]
GO
SET IDENTITY_INSERT [dbo].[categorias] ON 

INSERT [dbo].[categorias] ([IdCategoria], [NombreCategoria]) VALUES (1, N'Vestuario')
INSERT [dbo].[categorias] ([IdCategoria], [NombreCategoria]) VALUES (2, N'Calzado')
SET IDENTITY_INSERT [dbo].[categorias] OFF
GO
SET IDENTITY_INSERT [dbo].[productos] ON 

INSERT [dbo].[productos] ([IdProducto], [IdSubCategoria], [NombreProducto], [Precio], [Stock]) VALUES (1, 1, N'Disney', 50000, 10)
INSERT [dbo].[productos] ([IdProducto], [IdSubCategoria], [NombreProducto], [Precio], [Stock]) VALUES (2, 1, N'Fantasia', 20000, 50)
INSERT [dbo].[productos] ([IdProducto], [IdSubCategoria], [NombreProducto], [Precio], [Stock]) VALUES (3, 2, N'Ejecutiva', 250000, 5)
INSERT [dbo].[productos] ([IdProducto], [IdSubCategoria], [NombreProducto], [Precio], [Stock]) VALUES (4, 4, N'Cuero', 150000, 10)
INSERT [dbo].[productos] ([IdProducto], [IdSubCategoria], [NombreProducto], [Precio], [Stock]) VALUES (5, 4, N'Lona', 50000, 100)
INSERT [dbo].[productos] ([IdProducto], [IdSubCategoria], [NombreProducto], [Precio], [Stock]) VALUES (6, 5, N'Sandalias', 70000, 80)
SET IDENTITY_INSERT [dbo].[productos] OFF
GO
SET IDENTITY_INSERT [dbo].[sub_categorias] ON 

INSERT [dbo].[sub_categorias] ([IdSubCategoria], [IdCategoria], [NombreSubCategoria]) VALUES (1, 1, N'Infantil')
INSERT [dbo].[sub_categorias] ([IdSubCategoria], [IdCategoria], [NombreSubCategoria]) VALUES (2, 1, N'Dama')
INSERT [dbo].[sub_categorias] ([IdSubCategoria], [IdCategoria], [NombreSubCategoria]) VALUES (3, 1, N'Caballero')
INSERT [dbo].[sub_categorias] ([IdSubCategoria], [IdCategoria], [NombreSubCategoria]) VALUES (4, 2, N'Masculino')
INSERT [dbo].[sub_categorias] ([IdSubCategoria], [IdCategoria], [NombreSubCategoria]) VALUES (5, 2, N'Femenino')
SET IDENTITY_INSERT [dbo].[sub_categorias] OFF
GO
USE [master]
GO
ALTER DATABASE [CatalogoRopa] SET  READ_WRITE 
GO
