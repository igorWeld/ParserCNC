using System.Text.RegularExpressions;
using CNCSS.Data;

namespace CNCSS.Logic
{
    /// <summary>
    /// Парсер G-кода для обработки файлов управляющих программ
    /// </summary>
    public class GCodeParser
    {
        #region Поля

        /// <summary>Текущее состояние станка</summary>
        public MachineState State { get; }

        /// <summary>Список всех распарсенных команд</summary>
        public List<ParsedCommand> Commands { get; } = new();

        #endregion

        #region Конструктор

        /// <summary>Создать новый парсер</summary>
        public GCodeParser() => State = new MachineState();

        /// <summary>Создать парсер с существующим состоянием</summary>
        public GCodeParser(MachineState state) => State = state ?? new MachineState();

        #endregion

        #region Публичные методы

        /// <summary>Обработать файл управляющей программы</summary>
        public MachineState ProcessFile(string filePath)
        {
            State.Reset();
            Commands.Clear();

            if (!File.Exists(filePath))
                throw new FileNotFoundException($"Файл не найден: {filePath}");

            var lines = File.ReadAllLines(filePath);

            for (int i = 0; i < lines.Length; i++)
                ProcessLine(lines[i], i + 1);

            return State;
        }

        #endregion

        #region Приватные методы

        /// <summary>Обработать одну строку файла</summary>
        private void ProcessLine(string line, int lineNumber)
        {
            if (string.IsNullOrWhiteSpace(line))
                return;

            line = CleanLine(line);
            string? comment = ExtractComment(ref line);

            if (string.IsNullOrWhiteSpace(line))
            {
                if (!string.IsNullOrEmpty(comment))
                    Commands.Add(new ParsedCommand { LineNumber = lineNumber, Comment = comment });
                return;
            }

            var parameters = ParseParameters(line);

            // Извлечение ВСЕХ G-кодов и M-кодов
            var gCodes = ExtractAllCodes(line, GCodeRegistry.LETTER_G);
            var mCodes = ExtractAllCodes(line, GCodeRegistry.LETTER_M);

            var command = new ParsedCommand
            {
                LineNumber = lineNumber,
                RawLine = line,
                Comment = comment,
                Parameters = parameters,
                GCodes = gCodes,
                MCodes = mCodes
            };

            ApplyParameters(parameters, command);
            Commands.Add(command);
        }

        /// <summary>
        /// Извлечь все коды одной буквы из строки
        /// ИСПРАВЛЕНО: теперь корректно определяет G или M код
        /// </summary>
        private List<GCodeTemplate> ExtractAllCodes(string line, string letter)
        {
            var codes = new List<GCodeTemplate>();
            var matches = Regex.Matches(line, $@"({letter})(\d+)");

            foreach (Match match in matches)
            {
                if (int.TryParse(match.Groups[2].Value, out int number))
                {
                    // ИСПРАВЛЕНО: вызываем правильный метод в зависимости от буквы
                    GCodeTemplate? code = letter == GCodeRegistry.LETTER_G
                        ? GCodeRegistry.GetGCode(number)
                        : GCodeRegistry.GetMCode(number);

                    if (code.HasValue)
                        codes.Add(code.Value);
                }
            }

            return codes;
        }

        private string CleanLine(string line) => line.Trim().ToUpper();

        private string? ExtractComment(ref string line)
        {
            var matchParen = Regex.Match(line, @"\(([^)]*)\)");
            if (matchParen.Success)
            {
                line = line.Remove(matchParen.Index, matchParen.Length);
                return matchParen.Groups[1].Value.Trim();
            }

            int semiIndex = line.IndexOf(';');
            if (semiIndex >= 0)
            {
                string comment = line.Substring(semiIndex + 1).Trim();
                line = line.Substring(0, semiIndex);
                return comment;
            }

            return null;
        }

        private Dictionary<string, double> ParseParameters(string line)
        {
            var parameters = new Dictionary<string, double>();
            var matches = Regex.Matches(line, @"([A-Z])(-?\d+\.?\d*)");

            foreach (Match match in matches)
            {
                string letter = match.Groups[1].Value;
                if (double.TryParse(match.Groups[2].Value,
                    System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture,
                    out double value))
                {
                    parameters[letter] = value;
                }
            }

            return parameters;
        }

        private void ApplyParameters(Dictionary<string, double> parameters, ParsedCommand command)
        {
            State.SavePreviousPosition();

            // ШАГ 1: Обработка ВСЕХ G-кодов
            foreach (var gCode in command.GCodes)
            {
                ApplyGCode(gCode.Number, command);
            }

            // ШАГ 2: Обработка ВСЕХ M-кодов
            foreach (var mCode in command.MCodes)
            {
                ApplyMCode(mCode.Number, command);
            }

            // ШАГ 3: Обработка параметров (F, S, T, H, D)
            if (parameters.ContainsKey(GCodeRegistry.PARAM_F))
            {
                State.SetFeedRate(parameters[GCodeRegistry.PARAM_F]);
                command.FeedRate = parameters[GCodeRegistry.PARAM_F];
            }

            if (parameters.ContainsKey(GCodeRegistry.PARAM_S))
            {
                State.SetSpindleSpeed(parameters[GCodeRegistry.PARAM_S]);
                command.SpindleSpeed = parameters[GCodeRegistry.PARAM_S];
            }

            if (parameters.ContainsKey(GCodeRegistry.PARAM_T))
            {
                State.ToolNumber = (int)parameters[GCodeRegistry.PARAM_T];
                command.ToolNumber = (int)parameters[GCodeRegistry.PARAM_T];
            }

            if (parameters.ContainsKey(GCodeRegistry.PARAM_H))
            {
                State.ToolLengthOffset = (int)parameters[GCodeRegistry.PARAM_H];
                command.ToolLengthOffset = (int)parameters[GCodeRegistry.PARAM_H];
            }

            if (parameters.ContainsKey(GCodeRegistry.PARAM_D))
            {
                State.ToolRadiusOffset = (int)parameters[GCodeRegistry.PARAM_D];
                command.ToolRadiusOffset = (int)parameters[GCodeRegistry.PARAM_D];
            }

            // ШАГ 4: Обработка координат (В ПОСЛЕДНЮЮ ОЧЕРЕДЬ)
            double newX = State.X;
            double newY = State.Y;
            double newZ = State.Z;
            double newA = State.A;
            double newB = State.B;
            double newC = State.C;

            if (parameters.ContainsKey(GCodeRegistry.PARAM_X))
            {
                newX = State.IsAbsolute ? parameters[GCodeRegistry.PARAM_X] : State.X + parameters[GCodeRegistry.PARAM_X];
                command.X = newX;
            }

            if (parameters.ContainsKey(GCodeRegistry.PARAM_Y))
            {
                newY = State.IsAbsolute ? parameters[GCodeRegistry.PARAM_Y] : State.Y + parameters[GCodeRegistry.PARAM_Y];
                command.Y = newY;
            }

            if (parameters.ContainsKey(GCodeRegistry.PARAM_Z))
            {
                newZ = State.IsAbsolute ? parameters[GCodeRegistry.PARAM_Z] : State.Z + parameters[GCodeRegistry.PARAM_Z];
                command.Z = newZ;
            }

            if (parameters.ContainsKey(GCodeRegistry.PARAM_A))
            {
                newA = State.IsAbsolute ? parameters[GCodeRegistry.PARAM_A] : State.A + parameters[GCodeRegistry.PARAM_A];
                command.A = newA;
            }

            if (parameters.ContainsKey(GCodeRegistry.PARAM_B))
            {
                newB = State.IsAbsolute ? parameters[GCodeRegistry.PARAM_B] : State.B + parameters[GCodeRegistry.PARAM_B];
                command.B = newB;
            }

            if (parameters.ContainsKey(GCodeRegistry.PARAM_C))
            {
                newC = State.IsAbsolute ? parameters[GCodeRegistry.PARAM_C] : State.C + parameters[GCodeRegistry.PARAM_C];
                command.C = newC;
            }

            State.SetPosition(newX, newY, newZ, newA, newB, newC);
        }

        private void ApplyGCode(int number, ParsedCommand command)
        {
            var gCode = GCodeRegistry.GetGCode(number);
            if (!gCode.HasValue) return;

            if (!command.GCodes.Any(g => g.Number == number))
                command.GCodes.Add(gCode.Value);

            if (gCode == GCodeRegistry.G90) State.SetCoordinateMode(true);
            else if (gCode == GCodeRegistry.G91) State.SetCoordinateMode(false);
            else if (gCode == GCodeRegistry.G20) State.SetUnits(false);
            else if (gCode == GCodeRegistry.G21) State.SetUnits(true);
            else if (number >= 54 && number <= 59) State.SetCoordinateSystem(gCode.Value);
            else if (number >= 17 && number <= 19) State.SetPlane(gCode.Value);
            else if (GCodeRegistry.IsMovementCode(gCode)) State.SetMotionMode(gCode.Value);
            else if (number >= 40 && number <= 42) State.SetCutterCompensation(gCode.Value);
            else if (gCode == GCodeRegistry.G43 || gCode == GCodeRegistry.G44 || gCode == GCodeRegistry.G49) State.SetToolLengthCompensation(gCode.Value);
        }

        private void ApplyMCode(int number, ParsedCommand command)
        {
            var mCode = GCodeRegistry.GetMCode(number);
            if (!mCode.HasValue) return;

            if (!command.MCodes.Any(m => m.Number == number))
                command.MCodes.Add(mCode.Value);

            if (mCode == GCodeRegistry.M3) State.SetSpindle(true, true);
            else if (mCode == GCodeRegistry.M4) State.SetSpindle(true, false);
            else if (mCode == GCodeRegistry.M5) State.SetSpindle(false);
            else if (mCode == GCodeRegistry.M7 || mCode == GCodeRegistry.M8) State.SetCoolant(true);
            else if (mCode == GCodeRegistry.M9) State.SetCoolant(false);
        }

        #endregion
    }
}