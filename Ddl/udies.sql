-- phpMyAdmin SQL Dump
-- version 4.5.1
-- http://www.phpmyadmin.net
--
-- Servidor: 127.0.0.1
-- Tiempo de generación: 19-11-2025 a las 20:27:48
-- Versión del servidor: 10.1.10-MariaDB
-- Versión de PHP: 5.5.30

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Base de datos: `udies`
--

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `aspnetroleclaims`
--

CREATE TABLE `aspnetroleclaims` (
  `Id` int(11) NOT NULL,
  `RoleId` varchar(255) NOT NULL,
  `ClaimType` longtext,
  `ClaimValue` longtext
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `aspnetroles`
--

CREATE TABLE `aspnetroles` (
  `Id` varchar(255) NOT NULL,
  `Name` varchar(256) DEFAULT NULL,
  `NormalizedName` varchar(256) DEFAULT NULL,
  `ConcurrencyStamp` longtext
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

--
-- Volcado de datos para la tabla `aspnetroles`
--

INSERT INTO `aspnetroles` (`Id`, `Name`, `NormalizedName`, `ConcurrencyStamp`) VALUES
('07e181a4-6b9b-4e26-886b-925fb97565a2', 'admin', 'ADMIN', NULL),
('17096044-e5cd-4c06-a4a7-35c7a64c4fc4', 'user', 'USER', NULL);

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `aspnetuserclaims`
--

CREATE TABLE `aspnetuserclaims` (
  `Id` int(11) NOT NULL,
  `UserId` varchar(255) NOT NULL,
  `ClaimType` longtext,
  `ClaimValue` longtext
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `aspnetuserlogins`
--

CREATE TABLE `aspnetuserlogins` (
  `LoginProvider` varchar(255) NOT NULL,
  `ProviderKey` varchar(255) NOT NULL,
  `ProviderDisplayName` longtext,
  `UserId` varchar(255) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `aspnetuserroles`
--

CREATE TABLE `aspnetuserroles` (
  `UserId` varchar(255) NOT NULL,
  `RoleId` varchar(255) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

--
-- Volcado de datos para la tabla `aspnetuserroles`
--

INSERT INTO `aspnetuserroles` (`UserId`, `RoleId`) VALUES
('230e62de-b62f-454e-a7b9-aedaf795c1ef', '07e181a4-6b9b-4e26-886b-925fb97565a2'),
('24eefa71-72be-4de8-b3d6-9a8b3c6c9584', '07e181a4-6b9b-4e26-886b-925fb97565a2'),
('640925df-6b6f-4d03-b47e-26c86af6e1a3', '17096044-e5cd-4c06-a4a7-35c7a64c4fc4'),
('efad7feb-5d26-42a0-a0ae-334b32365c70', '17096044-e5cd-4c06-a4a7-35c7a64c4fc4'),
('266ad923-5887-42ae-aa21-f462bd4ae600', '17096044-e5cd-4c06-a4a7-35c7a64c4fc4'),
('163cb81a-3582-4ccd-930b-565eba8e943e', '17096044-e5cd-4c06-a4a7-35c7a64c4fc4'),
('9051d946-b06d-40b4-9f28-325f152b9317', '17096044-e5cd-4c06-a4a7-35c7a64c4fc4'),
('cf32ae94-860d-4992-850d-3118e7ec5f0c', '17096044-e5cd-4c06-a4a7-35c7a64c4fc4'),
('5b2bd6a2-85be-4720-ad72-36e13f74b51b', '17096044-e5cd-4c06-a4a7-35c7a64c4fc4'),
('2554803c-7ea9-4b55-a158-5581b8f1f135', '17096044-e5cd-4c06-a4a7-35c7a64c4fc4'),
('b2994a99-f742-4e37-97dd-d9478539cb05', '17096044-e5cd-4c06-a4a7-35c7a64c4fc4');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `aspnetusers`
--

CREATE TABLE `aspnetusers` (
  `Id` varchar(255) NOT NULL,
  `FechaNacimiento` datetime(6) NOT NULL,
  `UserName` varchar(256) DEFAULT NULL,
  `NormalizedUserName` varchar(256) DEFAULT NULL,
  `Email` varchar(256) DEFAULT NULL,
  `NormalizedEmail` varchar(256) DEFAULT NULL,
  `EmailConfirmed` tinyint(1) NOT NULL,
  `PasswordHash` longtext,
  `SecurityStamp` longtext,
  `ConcurrencyStamp` longtext,
  `PhoneNumber` longtext,
  `PhoneNumberConfirmed` tinyint(1) NOT NULL,
  `TwoFactorEnabled` tinyint(1) NOT NULL,
  `LockoutEnd` datetime(6) DEFAULT NULL,
  `LockoutEnabled` tinyint(1) NOT NULL,
  `AccessFailedCount` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

--
-- Volcado de datos para la tabla `aspnetusers`
--

INSERT INTO `aspnetusers` (`Id`, `FechaNacimiento`, `UserName`, `NormalizedUserName`, `Email`, `NormalizedEmail`, `EmailConfirmed`, `PasswordHash`, `SecurityStamp`, `ConcurrencyStamp`, `PhoneNumber`, `PhoneNumberConfirmed`, `TwoFactorEnabled`, `LockoutEnd`, `LockoutEnabled`, `AccessFailedCount`) VALUES
('230e62de-b62f-454e-a7b9-aedaf795c1ef', '2000-01-01 00:00:00.000000', 'jose@gmail.com', 'JOSE@GMAIL.COM', 'jose@gmail.com', 'JOSE@GMAIL.COM', 1, 'AQAAAAIAAYagAAAAECHNzHVs53/XhNuxlx9l8j5FY9LLDGJg4NoOr2xQI7wuL8ULoIELpouOh5G3mqbatg==', '5ZY22UPSVYEUB7666PHQWLIO2P7I5LLU', 'd116e1ae-29e8-40be-adf0-cac850d46a2e', '+573015489951', 0, 0, NULL, 1, 0),
('24eefa71-72be-4de8-b3d6-9a8b3c6c9584', '2002-04-28 00:00:00.000000', 'danielra1847@gmail.com', 'DANIELRA1847@GMAIL.COM', 'danielra1847@gmail.com', 'DANIELRA1847@GMAIL.COM', 1, 'AQAAAAIAAYagAAAAEO4B6YVCBpin6Gf5o2vIZxsV5MVVE6e0/qJoOWyhDThmsMA1bS7f6+rIm66NPTdmnw==', 'YZHUUDI7RBXT5W4VWS6ZSNNP64SN5WMG', 'd83b1310-b971-4249-917c-7c6e4eb2dabd', '+573242904462', 0, 0, NULL, 1, 0),
('640925df-6b6f-4d03-b47e-26c86af6e1a3', '2024-03-19 00:00:00.000000', 'Test9@gmail.com', 'TEST9@GMAIL.COM', 'Test9@gmail.com', 'TEST9@GMAIL.COM', 1, 'AQAAAAIAAYagAAAAEHvsYMpOu0gTvOrnO1AqbIN899Veu1Y7QaXAMfs2vAnbSKxwNUnDSXd8FzsFM+GBfg==', 'UQJCFS4ZOSCQLY2EQ2F3XH3IMTBHTGHO', 'b86f7ce1-90ce-41cb-a5e9-7892eadc3a35', '1234567890', 0, 0, NULL, 1, 0),
('efad7feb-5d26-42a0-a0ae-334b32365c70', '2023-04-06 00:00:00.000000', 'shueems75@gmail.com', 'SHUEEMS75@GMAIL.COM', 'shueems75@gmail.com', 'SHUEEMS75@GMAIL.COM', 1, 'AQAAAAIAAYagAAAAEIvXqVILe4ExzB0jJY5xbKFT3TOPK/ENgy7D7h6RRC2XBNiU1V4yk3gLqssLHneZOw==', '7JWHE33R72QRGNEWOZKYRJC52FC4XH62', 'd27c1a24-bf15-4f7c-8b65-5b6536b86a91', '3112055217', 0, 0, NULL, 1, 0),
('266ad923-5887-42ae-aa21-f462bd4ae600', '0001-01-01 00:00:00.000000', 'jhoan@usantoto.edu.co', 'JHOAN@USANTOTO.EDU.CO', 'jhoan@usantoto.edu.co', 'JHOAN@USANTOTO.EDU.CO', 1, 'AQAAAAIAAYagAAAAEMg7pgpPUGJgzgAmFLZsYAOaZuEUldZkgzcmSp8wiM0p2PehUgT821gZyWbCFwskzA==', 'N6PHFWW5JCZ2G5CDBXWEZTJAHWYS7NRJ', '68aa9539-8e72-4c48-9dda-63b686beaf16', NULL, 0, 0, NULL, 1, 0),
('163cb81a-3582-4ccd-930b-565eba8e943e', '2005-02-09 00:00:00.000000', 'juan@usantoto.edu.co', 'JUAN@USANTOTO.EDU.CO', 'juan@usantoto.edu.co', 'JUAN@USANTOTO.EDU.CO', 1, 'AQAAAAIAAYagAAAAEGC3IbZ5SiSkeRxF6utHFF5DX4XCvaVt6HiwDGVXTiI9qSAwuxMisbjvgfjJlSHt3g==', 'QKQYL3OUWVQSF6RSOASJ3WGEEZUK2TF3', 'b5965204-8af1-481d-9ff0-ace8be4def97', '3155418283', 0, 0, NULL, 1, 0),
('9051d946-b06d-40b4-9f28-325f152b9317', '0001-01-01 00:00:00.000000', 'prueba@usantoto.edu.co', 'PRUEBA@USANTOTO.EDU.CO', 'prueba@usantoto.edu.co', 'PRUEBA@USANTOTO.EDU.CO', 1, 'AQAAAAIAAYagAAAAENnqvYxTSwqFSE36RM2D7noY+i3Ro7LTqIPiX9+1UI/n5kHxy4WUL6P+DnqWJJMzLA==', '35YXW5UD2Z4U7DTJMYKBIZGC64YNCPWZ', '77957616-72c0-4f80-9a91-0d732fd84469', NULL, 0, 0, NULL, 1, 0),
('cf32ae94-860d-4992-850d-3118e7ec5f0c', '1979-06-12 00:00:00.000000', 'mateo@usantoto.edu.co', 'MATEO@USANTOTO.EDU.CO', 'mateo@usantoto.edu.co', 'MATEO@USANTOTO.EDU.CO', 1, 'AQAAAAIAAYagAAAAEM7yaw1clF+D2OLd7GMex190YLlEiK4ZwkFoH79Y4eCb00ZBRbM+fW48mA6JX/OGSg==', '76TJGABC5X4C7W3XFAQ3X2KFAIQ3RQ5C', 'fb4b07de-467b-4d59-a34c-972481a16a14', '3155418283', 0, 0, NULL, 1, 0),
('5b2bd6a2-85be-4720-ad72-36e13f74b51b', '0001-01-01 00:00:00.000000', 'prueba3@usantoto.edu.co', 'PRUEBA3@USANTOTO.EDU.CO', 'prueba3@usantoto.edu.co', 'PRUEBA3@USANTOTO.EDU.CO', 0, 'AQAAAAIAAYagAAAAEANmbZGtuQ8KeUmkiUt3AR1AF2cFIO0OB8rGhZm7E6HlQpFs1m7Fa9floeitT2BBmw==', 'WA7WSSM2SOD5XBMVWJOKLTO6UVUV4TIN', 'fcef3c3a-45e0-4e11-9b88-7881cbd9802b', NULL, 0, 0, NULL, 1, 0),
('2554803c-7ea9-4b55-a158-5581b8f1f135', '0001-01-01 00:00:00.000000', 'prueba3e@usantoto.edu.co', 'PRUEBA3E@USANTOTO.EDU.CO', 'prueba3e@usantoto.edu.co', 'PRUEBA3E@USANTOTO.EDU.CO', 1, 'AQAAAAIAAYagAAAAENaYzaeAxWQ7AsWh8nkoIlzrctiXYy7Qfu3QmnQ2BRNkocBuV7zP9lPVs3pru9PaPA==', 'FR6I5CKV5A2OY4WBJ6Q2XP4USPF3DGNA', '96d82212-7097-47bd-8da6-0a72de76b7e4', NULL, 0, 0, NULL, 1, 0),
('b2994a99-f742-4e37-97dd-d9478539cb05', '2025-10-16 00:00:00.000000', 'josed@usantoto.edu.co', 'JOSED@USANTOTO.EDU.CO', 'josed@usantoto.edu.co', 'JOSED@USANTOTO.EDU.CO', 1, 'AQAAAAIAAYagAAAAEMJ8t1tPcRaReQdligGXGmCUACFapLkR+6PK6Njm6UYqTR6wq+qvIoDsKqkxmXprLQ==', 'H5HN4T2WEMWMCWTUECE7V3W4JCC3R7MG', 'df5906ed-7d70-4337-9c0d-42c060604b39', '3155418283', 0, 0, NULL, 1, 0);

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `aspnetusertokens`
--

CREATE TABLE `aspnetusertokens` (
  `UserId` varchar(255) NOT NULL,
  `LoginProvider` varchar(255) NOT NULL,
  `Name` varchar(255) NOT NULL,
  `Value` longtext
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `convenios`
--

CREATE TABLE `convenios` (
  `Id` int(11) NOT NULL,
  `Nombre` longtext
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

--
-- Volcado de datos para la tabla `convenios`
--

INSERT INTO `convenios` (`Id`, `Nombre`) VALUES
(1, 'Sin Convenio'),
(2, 'Icetex');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `estadoacademicos`
--

CREATE TABLE `estadoacademicos` (
  `Id` int(11) NOT NULL,
  `Nombre` longtext NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

--
-- Volcado de datos para la tabla `estadoacademicos`
--

INSERT INTO `estadoacademicos` (`Id`, `Nombre`) VALUES
(1, 'Inscrito'),
(2, 'Retirado'),
(3, 'Activo'),
(4, 'Anulado'),
(5, 'Egresado'),
(6, 'Graduado'),
(7, 'Traslado'),
(8, ' Cancelado'),
(9, 'Borrado Financieramente'),
(10, 'Condicional'),
(11, 'Inactivo'),
(12, 'Sancion Disciplinaria');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `estadosnies`
--

CREATE TABLE `estadosnies` (
  `Id` int(11) NOT NULL,
  `Nombre` longtext
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

--
-- Volcado de datos para la tabla `estadosnies`
--

INSERT INTO `estadosnies` (`Id`, `Nombre`) VALUES
(1, 'Reportado'),
(2, 'En Inicio de Intervencion'),
(3, 'En Proceso de Intervencion'),
(4, 'Cerrado Con Exito'),
(5, 'CerradoSinExito'),
(0, 'prueba');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `estudiantes`
--

CREATE TABLE `estudiantes` (
  `Id` int(11) NOT NULL,
  `Nombres` varchar(50) NOT NULL,
  `Apellidos` varchar(50) NOT NULL,
  `Semestre` int(11) NOT NULL,
  `Codigo` longtext NOT NULL,
  `PeriodoAcademico` longtext NOT NULL,
  `EstadoAcademicoId` int(11) NOT NULL,
  `EstadoSniesId` int(11) NOT NULL,
  `ConvenioId` int(11) NOT NULL,
  `cedula` varchar(20) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

--
-- Volcado de datos para la tabla `estudiantes`
--

INSERT INTO `estudiantes` (`Id`, `Nombres`, `Apellidos`, `Semestre`, `Codigo`, `PeriodoAcademico`, `EstadoAcademicoId`, `EstadoSniesId`, `ConvenioId`, `cedula`) VALUES
(1, 'Jhoan Sebastian ', 'Mojica Suarez', 4, '2345148', 'Ingeniería de Sistemas', 1, 1, 2, '1053664205'),
(2, 'pipe', 'user', 6, '89763333', 'ADMINISTRACION', 11, 1, 1, '10536333333'),
(3, 'a', 'user', 4, '8976', 'Ingeniería de Sistemas', 11, 1, 1, 'efewfw');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `estudiantesforos`
--

CREATE TABLE `estudiantesforos` (
  `Id` int(11) NOT NULL,
  `EstudianteId` int(11) NOT NULL,
  `ForoId` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `foros`
--

CREATE TABLE `foros` (
  `Id` int(11) NOT NULL,
  `Asunto` varchar(100) NOT NULL,
  `FechaCreacion` datetime(6) NOT NULL,
  `Descripcion` varchar(254) NOT NULL,
  `UsuarioId` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

--
-- Volcado de datos para la tabla `foros`
--

INSERT INTO `foros` (`Id`, `Asunto`, `FechaCreacion`, `Descripcion`, `UsuarioId`) VALUES
(1, 'aaaaaaaaaaaaaa', '2025-10-29 23:38:10.284480', 'asc', 5),
(2, 'eeee', '2025-10-29 23:40:22.980493', 'eeee', 5);

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `materias`
--

CREATE TABLE `materias` (
  `Id` int(11) NOT NULL,
  `Nombre` longtext NOT NULL,
  `NumeroCreditos` int(11) NOT NULL,
  `IntensidadHoraria` int(11) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

--
-- Volcado de datos para la tabla `materias`
--

INSERT INTO `materias` (`Id`, `Nombre`, `NumeroCreditos`, `IntensidadHoraria`) VALUES
(4, '2025-1(1 Materia) Editado', 0, 4),
(5, '2025-1(2 Materia)', 0, 2),
(6, '2025-1(3 Materia)', 0, 3),
(7, '2025-1(4 Materia)', 0, 4),
(8, '2025-1(5 Materia)', 0, 5),
(9, '2025-1(6 Materia)', 0, 6),
(10, '2025-1(7 Materia)', 0, 7),
(11, '2025-2(7 Materia)', 0, 7),
(12, '2025-2(6 Materia)', 0, 6),
(13, '2025-2(5 Materia)', 0, 5),
(14, '2025-2(4 Materia)', 0, 4),
(15, '2025-2(3 Materia)', 0, 3),
(16, '2025-2(2 Materia)', 0, 2),
(17, '2025-2(1 Materia)', 0, 1),
(18, '2026-1(1 Materia)', 0, 1),
(19, '2026-1(2 Materia)', 0, 2),
(20, '2026-1(3 Materia)', 0, 3),
(21, '2026-1(4 Materia)', 0, 4),
(22, '2026-1(5 Materia)', 0, 5),
(23, '2026-1(6 Materia)', 0, 6),
(24, '2026-1(7 Materia)', 0, 7),
(0, 'PRUEBAAA', 0, 32);

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `rendimientos`
--

CREATE TABLE `rendimientos` (
  `Id` int(11) NOT NULL,
  `Fallas` int(11) NOT NULL,
  `MateriaId` int(11) NOT NULL,
  `EstudianteId` int(11) NOT NULL,
  `AjusteRazonable` tinyint(1) NOT NULL DEFAULT '0',
  `DescripcionAjusteRazonable` varchar(100) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

--
-- Volcado de datos para la tabla `rendimientos`
--

INSERT INTO `rendimientos` (`Id`, `Fallas`, `MateriaId`, `EstudianteId`, `AjusteRazonable`, `DescripcionAjusteRazonable`) VALUES
(5, 100, 8, 4, 0, NULL),
(6, 1, 13, 3, 1, 'Asistio porque perdió una materia por fallas'),
(7, 3, 22, 3, 0, NULL),
(8, 3, 10, 4, 0, NULL),
(9, 2, 23, 4, 0, NULL),
(10, 1, 9, 4, 0, NULL),
(11, 2, 24, 3, 1, NULL),
(0, 2, 4, 4, 1, 'd');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `usuarios`
--

CREATE TABLE `usuarios` (
  `Id` int(11) NOT NULL,
  `Nombres` varchar(50) NOT NULL,
  `Apellidos` varchar(50) NOT NULL,
  `UserId` varchar(255) DEFAULT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

--
-- Volcado de datos para la tabla `usuarios`
--

INSERT INTO `usuarios` (`Id`, `Nombres`, `Apellidos`, `UserId`) VALUES
(1, 'Luis Felipe', 'Morales Sandoval', 'efad7feb-5d26-42a0-a0ae-334b32365c70'),
(2, 'test33', 'user', '640925df-6b6f-4d03-b47e-26c86af6e1a3'),
(3, 'Juan Andres', 'Mojica', '163cb81a-3582-4ccd-930b-565eba8e943e'),
(4, 'Mateo', 'Acevedo', 'cf32ae94-860d-4992-850d-3118e7ec5f0c'),
(5, 'Jose Prueba', 'Jhoan', 'b2994a99-f742-4e37-97dd-d9478539cb05');

-- --------------------------------------------------------

--
-- Estructura de tabla para la tabla `__efmigrationshistory`
--

CREATE TABLE `__efmigrationshistory` (
  `MigrationId` varchar(150) NOT NULL,
  `ProductVersion` varchar(32) NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4;

--
-- Volcado de datos para la tabla `__efmigrationshistory`
--

INSERT INTO `__efmigrationshistory` (`MigrationId`, `ProductVersion`) VALUES
('20241103204821_udies', '8.0.10'),
('20241108220438_ajusterazonable', '8.0.10');

--
-- Índices para tablas volcadas
--

--
-- Indices de la tabla `aspnetroleclaims`
--
ALTER TABLE `aspnetroleclaims`
  ADD PRIMARY KEY (`Id`),
  ADD KEY `IX_AspNetRoleClaims_RoleId` (`RoleId`(191));

--
-- Indices de la tabla `estudiantes`
--
ALTER TABLE `estudiantes`
  ADD PRIMARY KEY (`Id`);

--
-- Indices de la tabla `foros`
--
ALTER TABLE `foros`
  ADD PRIMARY KEY (`Id`);

--
-- Indices de la tabla `usuarios`
--
ALTER TABLE `usuarios`
  ADD PRIMARY KEY (`Id`);

--
-- AUTO_INCREMENT de las tablas volcadas
--

--
-- AUTO_INCREMENT de la tabla `estudiantes`
--
ALTER TABLE `estudiantes`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=4;
--
-- AUTO_INCREMENT de la tabla `foros`
--
ALTER TABLE `foros`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=3;
--
-- AUTO_INCREMENT de la tabla `usuarios`
--
ALTER TABLE `usuarios`
  MODIFY `Id` int(11) NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=6;
/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
