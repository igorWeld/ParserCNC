namespace CNCSS.Data
{
    /// <summary>
    /// Распарсенная команда из файла
    /// </summary>
    public class ParsedCommand
    {
        /// <summary>Номер строки в исходном файле</summary>
        public int LineNumber { get; set; }

        /// <summary>Исходная строка кода (без комментариев)</summary>
        public string RawLine { get; set; } = string.Empty;

        /// <summary>Комментарий из строки (если есть)</summary>
        public string? Comment { get; set; }

        /// <summary>Все параметры строки в виде словаря (буква → значение)</summary>
        public Dictionary<string, double> Parameters { get; set; } = new();

        /// <summary>Список всех G-кодов из строки (может быть несколько: G40 G90)</summary>
        public List<GCodeTemplate> GCodes { get; set; } = new();

        /// <summary>Список всех M-кодов из строки (может быть несколько: M3 M8)</summary>
        public List<GCodeTemplate> MCodes { get; set; } = new();

        /// <summary>Координата X в абсолютных значениях</summary>
        public double? X { get; set; }

        /// <summary>Координата Y в абсолютных значениях</summary>
        public double? Y { get; set; }

        /// <summary>Координата Z в абсолютных значениях</summary>
        public double? Z { get; set; }

        /// <summary>Координата поворотной оси A в абсолютных значениях</summary>
        public double? A { get; set; }

        /// <summary>Координата поворотной оси B в абсолютных значениях</summary>
        public double? B { get; set; }

        /// <summary>Координата поворотной оси C в абсолютных значениях</summary>
        public double? C { get; set; }

        /// <summary>Скорость подачи (F)</summary>
        public double? FeedRate { get; set; }

        /// <summary>Скорость шпинделя (S)</summary>
        public double? SpindleSpeed { get; set; }

        /// <summary>Номер инструмента (T)</summary>
        public int? ToolNumber { get; set; }

        /// <summary>Корректор длины (H)</summary>
        public int? ToolLengthOffset { get; set; }

        /// <summary>Корректор радиуса (D)</summary>
        public int? ToolRadiusOffset { get; set; }

        /// <summary>
        /// Является ли команда движением
        /// True если есть хотя бы один G-код движения (G0, G1, G2, G3)
        /// </summary>
        public bool IsMovement => GCodes.Any(g => GCodeRegistry.IsMovementCode(g));

        /// <summary>
        /// Есть ли координаты в команде
        /// True если есть хотя бы одна ось (X, Y, Z, A, B, C)
        /// </summary>
        public bool HasCoordinates => X.HasValue || Y.HasValue || Z.HasValue || A.HasValue || B.HasValue || C.HasValue;

        /// <summary>
        /// Последний G-код (для обратной совместимости)
        /// </summary>
        public GCodeTemplate? GCode => GCodes.LastOrDefault();

        /// <summary>
        /// Последний M-код (для обратной совместимости)
        /// </summary>
        public GCodeTemplate? MCode => MCodes.LastOrDefault();
    }
}