-- phpMyAdmin SQL Dump
-- version 5.2.0
-- https://www.phpmyadmin.net/
--
-- Хост: 127.0.0.1:3306
-- Время создания: Дек 11 2026 г., 01:51
-- Версия сервера: 8.0.30
-- Версия PHP: 7.4.30

SET SQL_MODE = "NO_AUTO_VALUE_ON_ZERO";
START TRANSACTION;
SET time_zone = "+00:00";


/*!40101 SET @OLD_CHARACTER_SET_CLIENT=@@CHARACTER_SET_CLIENT */;
/*!40101 SET @OLD_CHARACTER_SET_RESULTS=@@CHARACTER_SET_RESULTS */;
/*!40101 SET @OLD_COLLATION_CONNECTION=@@COLLATION_CONNECTION */;
/*!40101 SET NAMES utf8mb4 */;

--
-- База данных: `pkgkh_students`
--

-- --------------------------------------------------------

--
-- Структура таблицы `audit_logs`
--

CREATE TABLE `audit_logs` (
  `id` int NOT NULL,
  `user_id` int NOT NULL,
  `action_text` varchar(255) COLLATE utf8mb4_unicode_ci NOT NULL,
  `action_time` datetime DEFAULT CURRENT_TIMESTAMP
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Дамп данных таблицы `audit_logs`
--

INSERT INTO `audit_logs` (`id`, `user_id`, `action_text`, `action_time`) VALUES
(1, 2, 'Вход в систему', '2026-12-10 00:40:45'),
(2, 2, 'Выход из учётной записи', '2026-12-10 00:41:34'),
(3, 3, 'Вход в систему', '2026-12-10 00:41:47'),
(4, 3, 'Выход из учётной записи', '2026-12-10 00:42:03'),
(5, 4, 'Вход в систему', '2026-12-10 00:42:17'),
(6, 4, 'Перевёл в архив: Кузнецова Елена Дмитриевна', '2026-12-10 00:42:26'),
(7, 4, 'Выход из учётной записи', '2026-12-10 00:43:59'),
(8, 2, 'Вход в систему', '2026-12-10 00:47:20'),
(9, 2, 'Вход в систему', '2026-12-10 00:47:57'),
(10, 2, 'Выход из учётной записи', '2026-12-10 00:49:13'),
(11, 2, 'Вход в систему', '2026-12-10 00:53:33'),
(12, 2, 'Сформировал справку для: Кузнецова Елена Дмитриевна', '2026-12-10 00:53:56'),
(13, 4, 'Вход в систему', '2026-12-10 00:58:09'),
(14, 4, 'Сформировал справку для: Кузнецова Елена Дмитриевна', '2026-12-10 00:58:26'),
(15, 4, 'Добавил личное дело: Смрнова Дарья Андреевна', '2026-12-10 01:03:36'),
(16, 4, 'Вход в систему', '2026-12-10 01:06:54'),
(17, 4, 'Добавил личное дело: Кирпич Софбя Александровна', '2026-12-10 01:09:03'),
(18, 4, 'Выход из учётной записи', '2026-12-10 01:09:36'),
(19, 3, 'Вход в систему', '2026-12-10 01:10:49'),
(20, 3, 'Выход из учётной записи', '2026-12-10 01:11:13'),
(21, 2, 'Вход в систему', '2026-12-10 01:11:21'),
(22, 2, 'Выход из учётной записи', '2026-12-10 01:11:28'),
(23, 1, 'Вход в систему', '2026-12-10 01:17:34'),
(24, 1, 'Вход в систему', '2026-12-10 01:22:06'),
(25, 1, 'Выход из учётной записи', '2026-12-10 01:22:50'),
(26, 1, 'Вход в систему', '2026-12-10 01:26:33'),
(27, 1, 'Вход в систему', '2026-12-10 01:29:17'),
(28, 1, 'Вход в систему', '2026-12-10 01:32:10'),
(29, 1, 'Вход в систему', '2026-12-10 01:34:26'),
(30, 1, 'Выход из учётной записи', '2026-12-10 01:34:39'),
(31, 1, 'Вход в систему', '2026-12-10 20:57:23'),
(32, 1, 'Выход из учётной записи', '2026-12-10 20:58:54'),
(33, 2, 'Вход в систему', '2026-12-10 20:59:24'),
(34, 2, 'Выход из учётной записи', '2026-12-10 20:59:47'),
(35, 3, 'Вход в систему', '2026-12-10 20:59:58'),
(36, 3, 'Выход из учётной записи', '2026-12-10 21:00:16'),
(37, 4, 'Вход в систему', '2026-12-10 21:00:22'),
(38, 1, 'Вход в систему', '2026-12-11 00:51:04'),
(39, 1, 'Вход в систему', '2026-12-11 00:54:37'),
(40, 1, 'Вход в систему', '2026-12-11 01:25:02'),
(41, 1, 'Выход из учётной записи', '2026-12-11 01:26:36'),
(42, 3, 'Вход в систему', '2026-12-11 01:26:49'),
(43, 3, 'Выход из учётной записи', '2026-12-11 01:30:58'),
(44, 1, 'Вход в систему', '2026-12-11 01:31:07');

-- --------------------------------------------------------

--
-- Структура таблицы `roles`
--

CREATE TABLE `roles` (
  `id` int NOT NULL,
  `role_name` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Дамп данных таблицы `roles`
--

INSERT INTO `roles` (`id`, `role_name`) VALUES
(1, 'Админ'),
(2, 'Деканат'),
(3, 'Профком'),
(4, 'Отдел кадров');

-- --------------------------------------------------------

--
-- Структура таблицы `students`
--

CREATE TABLE `students` (
  `id` int NOT NULL,
  `full_name` varchar(150) COLLATE utf8mb4_unicode_ci NOT NULL,
  `birth_date` date NOT NULL,
  `passport_data` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `phone` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL,
  `snils` varchar(14) COLLATE utf8mb4_unicode_ci NOT NULL,
  `group_id` int NOT NULL,
  `study_form` enum('Очная','Заочная','Очно-заочная') COLLATE utf8mb4_unicode_ci NOT NULL,
  `status` enum('Учится','Отчислен','Архив') COLLATE utf8mb4_unicode_ci DEFAULT 'Учится',
  `inn` varchar(12) COLLATE utf8mb4_unicode_ci DEFAULT 'Не указан',
  `social_status` varchar(100) COLLATE utf8mb4_unicode_ci DEFAULT 'Обычный'
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Дамп данных таблицы `students`
--

INSERT INTO `students` (`id`, `full_name`, `birth_date`, `passport_data`, `phone`, `snils`, `group_id`, `study_form`, `status`, `inn`, `social_status`) VALUES
(1, 'Смирнов Алексей Викторович', '2006-05-14', '4019 123456', '+7 (921) 111-22-33', '123-456-789 00', 1, 'Очная', 'Учится', 'Не указан', 'Обычный'),
(2, 'Кузнецова Елена Дмитриевна', '2005-11-20', '4018 654321', '+7 (911) 444-55-66', '987-654-321 01', 1, 'Очная', 'Архив', 'Не указан', 'Обычный'),
(3, 'Смрнова Дарья Андреевна', '2009-06-11', '4066 835314', '+7 (903) 939-73-32', '976-372-810 53', 8, 'Очная', 'Учится', 'Не указан', 'Обычный'),
(4, 'Кирпич Софбя Александровна', '2007-03-09', '4021 548921', '+7 (981) 745-12-89', '164-892-310 45', 11, 'Очно-заочная', 'Учится', 'Не указан', 'Обычный');

-- --------------------------------------------------------

--
-- Структура таблицы `study_groups`
--

CREATE TABLE `study_groups` (
  `id` int NOT NULL,
  `group_number` varchar(20) COLLATE utf8mb4_unicode_ci NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Дамп данных таблицы `study_groups`
--

INSERT INTO `study_groups` (`id`, `group_number`) VALUES
(1, 'ИП-24-4'),
(2, 'ИП-24-1'),
(3, 'ИС-23-2'),
(4, 'ИП-24-2'),
(5, 'ИП-24-3'),
(6, 'ИП-23-1'),
(7, 'ИП-23-2'),
(8, 'ИС-24-1'),
(9, 'ИС-24-2'),
(10, 'СА-24-1'),
(11, 'СА-23-1');

-- --------------------------------------------------------

--
-- Структура таблицы `users`
--

CREATE TABLE `users` (
  `id` int NOT NULL,
  `login` varchar(50) COLLATE utf8mb4_unicode_ci NOT NULL,
  `password` varchar(100) COLLATE utf8mb4_unicode_ci NOT NULL,
  `full_name` varchar(150) COLLATE utf8mb4_unicode_ci NOT NULL,
  `role_id` int NOT NULL
) ENGINE=InnoDB DEFAULT CHARSET=utf8mb4 COLLATE=utf8mb4_unicode_ci;

--
-- Дамп данных таблицы `users`
--

INSERT INTO `users` (`id`, `login`, `password`, `full_name`, `role_id`) VALUES
(1, 'admin', '1234', 'Системный администратор', 1),
(2, 'dekanat', '1234', 'Иванова М.П. (Деканат)', 2),
(3, 'profkom', '1234', 'Петров А.С. (Профком)', 3),
(4, 'kadry', '1234', 'Сидорова Е.В. (Отдел кадров)', 4);

--
-- Индексы сохранённых таблиц
--

--
-- Индексы таблицы `audit_logs`
--
ALTER TABLE `audit_logs`
  ADD PRIMARY KEY (`id`),
  ADD KEY `user_id` (`user_id`);

--
-- Индексы таблицы `roles`
--
ALTER TABLE `roles`
  ADD PRIMARY KEY (`id`);

--
-- Индексы таблицы `students`
--
ALTER TABLE `students`
  ADD PRIMARY KEY (`id`),
  ADD KEY `group_id` (`group_id`);

--
-- Индексы таблицы `study_groups`
--
ALTER TABLE `study_groups`
  ADD PRIMARY KEY (`id`);

--
-- Индексы таблицы `users`
--
ALTER TABLE `users`
  ADD PRIMARY KEY (`id`),
  ADD UNIQUE KEY `login` (`login`),
  ADD KEY `role_id` (`role_id`);

--
-- AUTO_INCREMENT для сохранённых таблиц
--

--
-- AUTO_INCREMENT для таблицы `audit_logs`
--
ALTER TABLE `audit_logs`
  MODIFY `id` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=45;

--
-- AUTO_INCREMENT для таблицы `roles`
--
ALTER TABLE `roles`
  MODIFY `id` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT для таблицы `students`
--
ALTER TABLE `students`
  MODIFY `id` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- AUTO_INCREMENT для таблицы `study_groups`
--
ALTER TABLE `study_groups`
  MODIFY `id` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=13;

--
-- AUTO_INCREMENT для таблицы `users`
--
ALTER TABLE `users`
  MODIFY `id` int NOT NULL AUTO_INCREMENT, AUTO_INCREMENT=5;

--
-- Ограничения внешнего ключа сохраненных таблиц
--

--
-- Ограничения внешнего ключа таблицы `audit_logs`
--
ALTER TABLE `audit_logs`
  ADD CONSTRAINT `audit_logs_ibfk_1` FOREIGN KEY (`user_id`) REFERENCES `users` (`id`);

--
-- Ограничения внешнего ключа таблицы `students`
--
ALTER TABLE `students`
  ADD CONSTRAINT `students_ibfk_1` FOREIGN KEY (`group_id`) REFERENCES `study_groups` (`id`);

--
-- Ограничения внешнего ключа таблицы `users`
--
ALTER TABLE `users`
  ADD CONSTRAINT `users_ibfk_1` FOREIGN KEY (`role_id`) REFERENCES `roles` (`id`);
COMMIT;

/*!40101 SET CHARACTER_SET_CLIENT=@OLD_CHARACTER_SET_CLIENT */;
/*!40101 SET CHARACTER_SET_RESULTS=@OLD_CHARACTER_SET_RESULTS */;
/*!40101 SET COLLATION_CONNECTION=@OLD_COLLATION_CONNECTION */;
