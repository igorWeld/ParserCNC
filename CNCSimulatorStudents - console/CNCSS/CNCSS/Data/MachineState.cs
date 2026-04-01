namespace CNCSS.Data
{
    /// <summary>
    /// Хранит текущее состояние ЧПУ станка
    /// Автоматически пересчитывает координаты в абсолютные при обновлении
    /// </summary>
    public class MachineState
    {
        #region Режимы и настройки

        /// <summary>
        /// Режим координат
        /// true = G90 (абсолютные координаты от нуля программы)
        /// false = G91 (относительные координаты от текущей позиции)
        /// </summary>
        public bool IsAbsolute { get; set; } = true;

        /// <summary>
        /// Единицы измерения
        /// true = G21 (миллиметры)
        /// false = G20 (дюймы)
        /// </summary>
        public bool IsMetric { get; set; } = true;

        /// <summary>Текущая система координат (G54-G59)</summary>
        public GCodeTemplate CurrentCoordinateSystem { get; set; } = GCodeRegistry.G54;

        /// <summary>Текущая рабочая плоскость для дуг (G17-G19)</summary>
        public GCodeTemplate CurrentPlane { get; set; } = GCodeRegistry.G17;

        /// <summary>Текущий режим движения (G0-G3)</summary>
        public GCodeTemplate CurrentMotionMode { get; set; } = GCodeRegistry.G0;

        /// <summary>Текущая коррекция радиуса инструмента (G40-G42)</summary>
        public GCodeTemplate CutterCompensation { get; set; } = GCodeRegistry.G40;

        /// <summary>Текущая коррекция длины инструмента (G43, G44, G49)</summary>
        public GCodeTemplate ToolLengthCompensation { get; set; } = GCodeRegistry.G49;

        #endregion

        #region Текущая позиция (абсолютная)

        /// <summary>Абсолютная координата X</summary>
        public double X { get; set; } = 0;

        /// <summary>Абсолютная координата Y</summary>
        public double Y { get; set; } = 0;

        /// <summary>Абсолютная координата Z</summary>
        public double Z { get; set; } = 0;

        /// <summary>Абсолютная координата поворотной оси A</summary>
        public double A { get; set; } = 0;

        /// <summary>Абсолютная координата поворотной оси B</summary>
        public double B { get; set; } = 0;

        /// <summary>Абсолютная координата поворотной оси C</summary>
        public double C { get; set; } = 0;

        #endregion

        #region Предыдущая позиция (абсолютная)

        /// <summary>Предыдущая абсолютная координата X</summary>
        public double PreviousX { get; private set; } = 0;

        /// <summary>Предыдущая абсолютная координата Y</summary>
        public double PreviousY { get; private set; } = 0;

        /// <summary>Предыдущая абсолютная координата Z</summary>
        public double PreviousZ { get; private set; } = 0;

        /// <summary>Предыдущая абсолютная координата A</summary>
        public double PreviousA { get; private set; } = 0;

        /// <summary>Предыдущая абсолютная координата B</summary>
        public double PreviousB { get; private set; } = 0;

        /// <summary>Предыдущая абсолютная координата C</summary>
        public double PreviousC { get; private set; } = 0;

        #endregion

        #region Параметры обработки

        /// <summary>Текущая скорость подачи (F)</summary>
        public double FeedRate { get; set; } = 0;

        /// <summary>Текущая скорость шпинделя (S) в об/мин</summary>
        public double SpindleSpeed { get; set; } = 0;

        /// <summary>Шпиндель включён</summary>
        public bool IsSpindleOn { get; set; } = false;

        /// <summary>
        /// Направление вращения шпинделя
        /// true = по часовой стрелке (M3)
        /// false = против часовой стрелки (M4)
        /// </summary>
        public bool IsSpindleCW { get; set; } = false;

        /// <summary>Охлаждение включено</summary>
        public bool IsCoolantOn { get; set; } = false;

        /// <summary>Текущий номер инструмента (T)</summary>
        public int? ToolNumber { get; set; }

        /// <summary>Текущий корректор длины (H)</summary>
        public int? ToolLengthOffset { get; set; }

        /// <summary>Текущий корректор радиуса (D)</summary>
        public int? ToolRadiusOffset { get; set; }

        #endregion

        #region Конструктор

        /// <summary>Создать новое состояние станка со значениями по умолчанию</summary>
        public MachineState() => Reset();

        #endregion

        #region Методы управления состоянием

        /// <summary>
        /// Сбросить состояние к значениям по умолчанию
        /// Вызывается перед обработкой нового файла
        /// </summary>
        public void Reset()
        {
            // Режимы
            IsAbsolute = true;
            IsMetric = true;
            CurrentCoordinateSystem = GCodeRegistry.G54;
            CurrentPlane = GCodeRegistry.G17;
            CurrentMotionMode = GCodeRegistry.G0;
            CutterCompensation = GCodeRegistry.G40;
            ToolLengthCompensation = GCodeRegistry.G49;

            // Позиция
            X = 0; Y = 0; Z = 0;
            A = 0; B = 0; C = 0;

            // Предыдущая позиция
            PreviousX = 0; PreviousY = 0; PreviousZ = 0;
            PreviousA = 0; PreviousB = 0; PreviousC = 0;

            // Параметры
            FeedRate = 0;
            SpindleSpeed = 0;
            IsSpindleOn = false;
            IsSpindleCW = false;
            IsCoolantOn = false;
            ToolNumber = null;
            ToolLengthOffset = null;
            ToolRadiusOffset = null;
        }

        /// <summary>
        /// Сохранить текущую позицию как предыдущую
        /// Вызывается перед обновлением позиции
        /// </summary>
        public void SavePreviousPosition()
        {
            PreviousX = X;
            PreviousY = Y;
            PreviousZ = Z;
            PreviousA = A;
            PreviousB = B;
            PreviousC = C;
        }

        /// <summary>
        /// Обновить позицию с автоматическим пересчётом в абсолютные координаты
        /// Учитывает режим G90/G91
        /// </summary>
        /// <param name="x">Значение X из G-кода</param>
        /// <param name="y">Значение Y из G-кода</param>
        /// <param name="z">Значение Z из G-кода</param>
        /// <param name="a">Значение A из G-кода</param>
        /// <param name="b">Значение B из G-кода</param>
        /// <param name="c">Значение C из G-кода</param>
        public void UpdatePosition(double? x, double? y, double? z, double? a = null, double? b = null, double? c = null)
        {
            SavePreviousPosition();

            if (x.HasValue)
                X = IsAbsolute ? x.Value : X + x.Value;

            if (y.HasValue)
                Y = IsAbsolute ? y.Value : Y + y.Value;

            if (z.HasValue)
                Z = IsAbsolute ? z.Value : Z + z.Value;

            if (a.HasValue)
                A = IsAbsolute ? a.Value : A + a.Value;

            if (b.HasValue)
                B = IsAbsolute ? b.Value : B + b.Value;

            if (c.HasValue)
                C = IsAbsolute ? c.Value : C + c.Value;
        }

        /// <summary>
        /// Установить позицию напрямую (без пересчёта)
        /// </summary>
        public void SetPosition(double x, double y, double z, double a = 0, double b = 0, double c = 0)
        {
            SavePreviousPosition();
            X = x; Y = y; Z = z;
            A = a; B = b; C = c;
        }

        /// <summary>Установить режим координат (G90/G91)</summary>
        public void SetCoordinateMode(bool isAbsolute) => IsAbsolute = isAbsolute;

        /// <summary>Установить единицы измерения (G20/G21)</summary>
        public void SetUnits(bool isMetric) => IsMetric = isMetric;

        /// <summary>Установить систему координат (G54-G59)</summary>
        public void SetCoordinateSystem(GCodeTemplate system)
        {
            if (system.Letter == GCodeRegistry.LETTER_G && system.Number >= 54 && system.Number <= 59)
                CurrentCoordinateSystem = system;
        }

        /// <summary>Установить рабочую плоскость (G17-G19)</summary>
        public void SetPlane(GCodeTemplate plane)
        {
            if (plane.Letter == GCodeRegistry.LETTER_G && plane.Number >= 17 && plane.Number <= 19)
                CurrentPlane = plane;
        }

        /// <summary>Установить режим движения (G0-G3)</summary>
        public void SetMotionMode(GCodeTemplate mode)
        {
            if (GCodeRegistry.IsMovementCode(mode))
                CurrentMotionMode = mode;
        }

        /// <summary>Установить скорость подачи (F)</summary>
        public void SetFeedRate(double feedRate) => FeedRate = feedRate;

        /// <summary>Установить скорость шпинделя (S)</summary>
        public void SetSpindleSpeed(double speed) => SpindleSpeed = speed;

        /// <summary>Включить/выключить шпиндель</summary>
        /// <param name="on">Включить или выключить</param>
        /// <param name="clockwise">Направление вращения (по часовой = true)</param>
        public void SetSpindle(bool on, bool clockwise = true)
        {
            IsSpindleOn = on;
            IsSpindleCW = clockwise;
        }

        /// <summary>Включить/выключить охлаждение</summary>
        public void SetCoolant(bool on) => IsCoolantOn = on;

        /// <summary>Установить инструмент и корректоры</summary>
        public void SetTool(int? toolNumber, int? lengthOffset = null, int? radiusOffset = null)
        {
            ToolNumber = toolNumber;
            ToolLengthOffset = lengthOffset;
            ToolRadiusOffset = radiusOffset;
        }

        /// <summary>Установить коррекцию радиуса (G40-G42)</summary>
        public void SetCutterCompensation(GCodeTemplate compensation)
        {
            if (compensation.Letter == GCodeRegistry.LETTER_G && compensation.Number >= 40 && compensation.Number <= 42)
                CutterCompensation = compensation;
        }

        /// <summary>Установить коррекцию длины (G43, G44, G49)</summary>
        public void SetToolLengthCompensation(GCodeTemplate compensation)
        {
            if (compensation.Letter == GCodeRegistry.LETTER_G && (compensation.Number == 43 || compensation.Number == 44 || compensation.Number == 49))
                ToolLengthCompensation = compensation;
        }

        #endregion

        #region Методы получения данных

        /// <summary>Получить текущую позицию всеми осями</summary>
        public double[] GetPosition() => new[] { X, Y, Z, A, B, C };

        /// <summary>Получить позицию только XYZ</summary>
        public double[] GetXYZ() => new[] { X, Y, Z };

        /// <summary>Получить предыдущую позицию</summary>
        public double[] GetPreviousPosition() => new[] { PreviousX, PreviousY, PreviousZ, PreviousA, PreviousB, PreviousC };

        /// <summary>
        /// Проверить, изменилась ли позиция
        /// </summary>
        /// <param name="tolerance">Допуск для сравнения (по умолчанию 0.001)</param>
        /// <returns>True если позиция изменилась</returns>
        public bool HasPositionChanged(double tolerance = 0.001)
        {
            return Math.Abs(X - PreviousX) > tolerance ||
                   Math.Abs(Y - PreviousY) > tolerance ||
                   Math.Abs(Z - PreviousZ) > tolerance ||
                   Math.Abs(A - PreviousA) > tolerance ||
                   Math.Abs(B - PreviousB) > tolerance ||
                   Math.Abs(C - PreviousC) > tolerance;
        }

        /// <summary>Получить приращение координат (дельта)</summary>
        public double[] GetDelta()
        {
            return new[]
            {
                X - PreviousX, Y - PreviousY, Z - PreviousZ,
                A - PreviousA, B - PreviousB, C - PreviousC
            };
        }

        #endregion
    }
}