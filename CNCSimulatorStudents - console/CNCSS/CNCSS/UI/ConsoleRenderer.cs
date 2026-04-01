using CNCSS.Data;
using CNCSS.Logic;

namespace CNCSS.UI
{
    /// <summary>
    /// Отвечает за визуализацию данных в консоли
    /// </summary>
    public static class ConsoleRenderer
    {
        /// <summary>Вывод заголовка раздела</summary>
        public static void RenderHeader(string title) => Console.WriteLine($"=== {title} ===\n");

        /// <summary>Вывод информационной строки</summary>
        public static void RenderInfo(string message) => Console.WriteLine(message);

        /// <summary>Вывод разделительной линии</summary>
        public static void RenderSeparator() => Console.WriteLine(new string('-', 80));

        /// <summary>
        /// Получить цвет для типа перемещения
        /// </summary>
        private static ConsoleColor GetMovementColor(GCodeTemplate? gCode)
        {
            if (!gCode.HasValue)
                return ConsoleColor.White;

            return gCode.Value.Number switch
            {
                0 => ConsoleColor.Red,      // 🔴 G0 - ускоренное
                1 => ConsoleColor.Green,    // 🟢 G1 - рабочая подача
                2 => ConsoleColor.Blue,     // 🔵 G2 - дуга по часовой
                3 => ConsoleColor.Blue,     // 🔵 G3 - дуга против часовой
                _ => ConsoleColor.White     // ⚪ Остальное
            };
        }

        /// <summary>
        /// Вывод обработанной строки G-кода
        /// </summary>
        public static void PrintLine(int lineNumber, string? comment, ParsedCommand command, MachineState prevState, MachineState currentState)
        {
            // Номер строки - серый
            Console.ForegroundColor = ConsoleColor.Gray;
            Console.Write($"N{lineNumber:D3}: ");
            Console.ResetColor();

            // Определяем текущий режим движения для окраски координат
            GCodeTemplate? movementCode = null;
            if (command.GCodes.Any(g => g.Number >= 0 && g.Number <= 3))
            {
                movementCode = command.GCodes.First(g => g.Number >= 0 && g.Number <= 3);
            }
            else if (command.HasCoordinates)
            {
                // Если есть координаты но нет G-кода движения, используем модальный режим
                movementCode = GCodeRegistry.G1; // По умолчанию G1
            }

            ConsoleColor coordinateColor = GetMovementColor(movementCode);

            // Все G-коды (с цветовой индикацией для режимов движения)
            foreach (var gCode in command.GCodes)
            {
                if (gCode == GCodeRegistry.G0)
                {
                    Console.ForegroundColor = ConsoleColor.Red;
                    Console.Write($"{gCode} ");
                    Console.ResetColor();
                }
                else if (gCode == GCodeRegistry.G1)
                {
                    Console.ForegroundColor = ConsoleColor.Green;
                    Console.Write($"{gCode} ");
                    Console.ResetColor();
                }
                else if (gCode == GCodeRegistry.G2 || gCode == GCodeRegistry.G3)
                {
                    Console.ForegroundColor = ConsoleColor.Blue;
                    Console.Write($"{gCode} ");
                    Console.ResetColor();
                }
                else
                {
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    Console.Write($"{gCode} ");
                    Console.ResetColor();
                }
            }

            // Все M-коды - фиолетовый
            foreach (var mCode in command.MCodes)
            {
                Console.ForegroundColor = ConsoleColor.Magenta;
                Console.Write($"{mCode} ");
                Console.ResetColor();
            }

            // Координаты - цвет зависит от типа перемещения
            Console.ForegroundColor = coordinateColor;
            if (command.X.HasValue) Console.Write($"{GCodeRegistry.PARAM_X}{command.X.Value:F3} ");
            if (command.Y.HasValue) Console.Write($"{GCodeRegistry.PARAM_Y}{command.Y.Value:F3} ");
            if (command.Z.HasValue) Console.Write($"{GCodeRegistry.PARAM_Z}{command.Z.Value:F3} ");
            if (command.A.HasValue) Console.Write($"{GCodeRegistry.PARAM_A}{command.A.Value:F3} ");
            if (command.B.HasValue) Console.Write($"{GCodeRegistry.PARAM_B}{command.B.Value:F3} ");
            if (command.C.HasValue) Console.Write($"{GCodeRegistry.PARAM_C}{command.C.Value:F3} ");
            Console.ResetColor();

            // Подача и обороты - белый
            if (command.FeedRate.HasValue)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write($"{GCodeRegistry.PARAM_F}{command.FeedRate.Value:F1} ");
                Console.ResetColor();
            }
            if (command.SpindleSpeed.HasValue)
            {
                Console.ForegroundColor = ConsoleColor.White;
                Console.Write($"{GCodeRegistry.PARAM_S}{command.SpindleSpeed.Value:F0} ");
                Console.ResetColor();
            }

            // Комментарий - тёмно-зелёный
            if (!string.IsNullOrEmpty(comment))
            {
                Console.ForegroundColor = ConsoleColor.DarkGreen;
                Console.Write($"; {comment}");
                Console.ResetColor();
            }

            Console.WriteLine();

            // Изменения состояния
            PrintChangedState(prevState, currentState, command, coordinateColor);
        }

        /// <summary>
        /// Вывод только изменённых параметров состояния
        /// </summary>
        public static void PrintChangedState(MachineState prevState, MachineState currentState, ParsedCommand command, ConsoleColor movementColor)
        {
            var changes = new List<string>();

            // 1. G-коды из команды
            foreach (var gCode in command.GCodes)
            {
                if (gCode == GCodeRegistry.G90)
                    changes.Add($"{GCodeRegistry.G90} (Абсолютный)");
                else if (gCode == GCodeRegistry.G91)
                    changes.Add($"{GCodeRegistry.G91} (Относительный)");
                else if (gCode == GCodeRegistry.G20)
                    changes.Add($"{GCodeRegistry.G20} (дюймы)");
                else if (gCode == GCodeRegistry.G21)
                    changes.Add($"{GCodeRegistry.G21} (мм)");
                else if (gCode.Number >= 54 && gCode.Number <= 59)
                    changes.Add($"{gCode} (Система координат)");
                else if (gCode.Number >= 17 && gCode.Number <= 19)
                    changes.Add($"{gCode} (Плоскость)");
                else if (gCode.Number >= 40 && gCode.Number <= 42)
                    changes.Add($"{gCode} (Коррекция радиуса)");
                else if (gCode == GCodeRegistry.G43 || gCode == GCodeRegistry.G44 || gCode == GCodeRegistry.G49)
                    changes.Add($"{gCode} (Коррекция длины)");
                else if (gCode == GCodeRegistry.G0)
                    changes.Add($"{gCode} (Ускоренное)");
                else if (gCode == GCodeRegistry.G1)
                    changes.Add($"{gCode} (Рабочая подача)");
                else if (gCode == GCodeRegistry.G2)
                    changes.Add($"{gCode} (Дуга по часовой)");
                else if (gCode == GCodeRegistry.G3)
                    changes.Add($"{gCode} (Дуга против часовой)");
            }

            // 2. M-коды из команды
            foreach (var mCode in command.MCodes)
            {
                if (mCode == GCodeRegistry.M3)
                    changes.Add($"{GCodeRegistry.M3} (Шпиндель ВКЛ по часовой)");
                else if (mCode == GCodeRegistry.M4)
                    changes.Add($"{GCodeRegistry.M4} (Шпиндель ВКЛ против)");
                else if (mCode == GCodeRegistry.M5)
                    changes.Add($"{GCodeRegistry.M5} (Шпиндель ВЫКЛ)");
                else if (mCode == GCodeRegistry.M6)
                    changes.Add($"{GCodeRegistry.M6} (Смена инструмента)");
                else if (mCode == GCodeRegistry.M7)
                    changes.Add($"{GCodeRegistry.M7} (Охлаждение туман ВКЛ)");
                else if (mCode == GCodeRegistry.M8)
                    changes.Add($"{GCodeRegistry.M8} (Охлаждение СОЖ ВКЛ)");
                else if (mCode == GCodeRegistry.M9)
                    changes.Add($"{GCodeRegistry.M9} (Охлаждение ВЫКЛ)");
                else if (mCode == GCodeRegistry.M0)
                    changes.Add($"{GCodeRegistry.M0} (Остановка программы)");
                else if (mCode == GCodeRegistry.M1)
                    changes.Add($"{GCodeRegistry.M1} (Условная остановка)");
                else if (mCode == GCodeRegistry.M2)
                    changes.Add($"{GCodeRegistry.M2} (Конец программы)");
                else if (mCode == GCodeRegistry.M30)
                    changes.Add($"{GCodeRegistry.M30} (Конец программы с возвратом)");
            }

            // 3. Параметры (F, S, T, H, D)
            if (command.FeedRate.HasValue && Math.Abs(command.FeedRate.Value - prevState.FeedRate) > 0.01)
            {
                changes.Add($"{GCodeRegistry.PARAM_F}{command.FeedRate.Value:F1}");
            }

            if (command.SpindleSpeed.HasValue && Math.Abs(command.SpindleSpeed.Value - prevState.SpindleSpeed) > 1)
            {
                changes.Add($"{GCodeRegistry.PARAM_S}{command.SpindleSpeed.Value:F0}");
            }

            if (command.ToolNumber.HasValue && command.ToolNumber != prevState.ToolNumber)
            {
                changes.Add($"{GCodeRegistry.PARAM_T}{command.ToolNumber}");
            }

            if (command.ToolLengthOffset.HasValue && command.ToolLengthOffset != prevState.ToolLengthOffset)
            {
                changes.Add($"{GCodeRegistry.PARAM_H}{command.ToolLengthOffset}");
            }

            if (command.ToolRadiusOffset.HasValue && command.ToolRadiusOffset != prevState.ToolRadiusOffset)
            {
                changes.Add($"{GCodeRegistry.PARAM_D}{command.ToolRadiusOffset}");
            }

            // 4. Координаты (только если позиция изменилась)
            if (currentState.HasPositionChanged())
            {
                changes.Add($"{GCodeRegistry.PARAM_X}{currentState.X:F3} {GCodeRegistry.PARAM_Y}{currentState.Y:F3} {GCodeRegistry.PARAM_Z}{currentState.Z:F3}");
            }

            // Вывод изменений
            if (changes.Count > 0)
            {
                // Цвет изменений соответствует типу перемещения
                Console.ForegroundColor = changes.Any(c => c.Contains("G0")) ? ConsoleColor.Red :
                                          changes.Any(c => c.Contains("G1")) ? ConsoleColor.Green :
                                          changes.Any(c => c.Contains("G2") || c.Contains("G3")) ? ConsoleColor.Blue :
                                          ConsoleColor.Cyan;
                Console.WriteLine($"      → {string.Join(" | ", changes)}");
                Console.ResetColor();
            }
        }

        /// <summary>Вывод финального состояния станка</summary>
        public static void RenderFinalState(MachineState state)
        {
            Console.WriteLine("=== Финальное состояние ===");
            Console.WriteLine($"Позиция: {GCodeRegistry.PARAM_X}={state.X:F3}, {GCodeRegistry.PARAM_Y}={state.Y:F3}, {GCodeRegistry.PARAM_Z}={state.Z:F3}");
            Console.WriteLine($"Режим: {(state.IsAbsolute ? GCodeRegistry.G90 : GCodeRegistry.G91)}");
            Console.WriteLine($"Единицы: {(state.IsMetric ? GCodeRegistry.G21 : GCodeRegistry.G20)}");
            Console.WriteLine($"Подача: {GCodeRegistry.PARAM_F}{state.FeedRate:F1}");
            Console.WriteLine($"Шпиндель: {(state.IsSpindleOn ? "Вкл" : "Выкл")} {GCodeRegistry.PARAM_S}{state.SpindleSpeed:F0}");
            Console.WriteLine($"СОЖ: {(state.IsCoolantOn ? "Вкл" : "Выкл")}");
            Console.WriteLine($"Инструмент: {GCodeRegistry.PARAM_T}{state.ToolNumber?.ToString() ?? "-"}");
            Console.WriteLine();
        }

        /// <summary>Вывод статистики обработки</summary>
        public static void RenderStatistics(List<ParsedCommand> commands)
        {
            Console.WriteLine("=== Статистика ===");
            Console.WriteLine($"Всего команд: {commands.Count}");
            Console.WriteLine($"Перемещений: {commands.Count(c => c.IsMovement)}");
            Console.WriteLine($"Комментариев: {commands.Count(c => !string.IsNullOrEmpty(c.Comment) && !c.GCodes.Any() && !c.MCodes.Any())}");
            Console.WriteLine($"M-команд: {commands.Sum(c => c.MCodes.Count)}");

            Console.WriteLine($"Ускоренных (G0): {commands.Count(c => c.GCodes.Any(g => g == GCodeRegistry.G0))}");
            Console.WriteLine($"Рабочих подач (G1): {commands.Count(c => c.GCodes.Any(g => g == GCodeRegistry.G1))}");
            Console.WriteLine($"Дуг (G2/G3): {commands.Count(c => c.GCodes.Any(g => g == GCodeRegistry.G2 || g == GCodeRegistry.G3))}");
        }

        /// <summary>Вывод приглашения к выходу</summary>
        public static void RenderExitPrompt()
        {
            Console.WriteLine("\nНажмите любую клавишу для выхода...");
        }

        /// <summary>Вывод сообщения о создании файла</summary>
        public static void RenderFileCreated(string filePath) => Console.WriteLine($"Создан тестовый файл: {filePath}\n");
    }
}