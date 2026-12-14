-- phpMyAdmin SQL Dump
-- version 5.2.2
-- https://www.phpmyadmin.net/
--
-- Gép: localhost:3306
-- Létrehozás ideje: 2026. Dec 07. 06:47
-- Kiszolgáló verziója: 8.4.3
-- PHP verzió: 8.3.16

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- Adatbázis: `moviedb`
--

-- --------------------------------------------------------

--
-- Tábla szerkezet ehhez a táblához `movies`
--

CREATE TABLE `movies` (
  `id` int NOT NULL,
  `title` varchar(100) COLLATE utf8mb4_hungarian_ci NOT NULL,
  `genre` varchar(50) COLLATE utf8mb4_hungarian_ci NOT NULL,
  `year` int NOT NULL,
  `rating` double NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_hungarian_ci;

--
-- A tábla adatainak kiíratása `movies`
--

INSERT INTO `movies` (`id`, `title`, `genre`, `year`, `rating`) VALUES
(1, 'Interstellar', 'Sci-fi', 2014, 8.7),
(2, 'A remény rabjai', 'Dráma', 1994, 9.3),
(3, 'Eredet', 'Sci-fi', 2010, 8.8),
(4, 'Gladiátor', 'Akció', 2000, 8.5),
(5, 'Titanic', 'Romantikus', 1997, 7.9),
(6, 'A keresztapa', 'Krimi', 1972, 9.2),
(7, 'Forrest Gump', 'Dráma', 1994, 8.8),
(8, 'Mátrix', 'Sci-fi', 1999, 8.7),
(9, 'Joker', 'Dráma', 2019, 8.4),
(10, 'Vissza a jövőbe', 'Sci-fi', 1985, 8.5);

--
-- Indexek a kiírt táblákhoz
--

--
-- A tábla indexei `movies`
--
ALTER TABLE `movies`
  ADD PRIMARY KEY (`id`);

--
-- A kiírt táblák AUTO_INCREMENT értéke
--

--
-- AUTO_INCREMENT a táblához `movies`
--
ALTER TABLE `movies`
  MODIFY `id` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=11;
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
