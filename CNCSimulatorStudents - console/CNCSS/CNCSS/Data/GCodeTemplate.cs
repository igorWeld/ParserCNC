namespace CNCSS.Data
{
    /// <summary>
    /// Тип модальности команды G-кода
    /// Определяет, действует ли команда постоянно или только в одной строке
    /// </summary>
    public enum CommandModality
    {
        /// <summary>
        /// Не модальная команда
        /// Действует только в текущей строке программы
        /// Примеры: G4 (выдержка), G28 (возврат в ноль), M0 (остановка)
        /// </summary>
        NonModal,

        /// <summary>
        /// Модальная команда
        /// Действует постоянно до изменения другой командой
        /// Примеры: G0/G1 (движение), G90/G91 (режим координат), M3/M8 (шпиндель/охлаждение)
        /// </summary>
        Modal
    }

    /// <summary>
    /// Шаблон G/M кода
    /// Представляет команду ЧПУ с тремя основными значениями:
    /// 1. Буква (G или M)
    /// 2. Числовое значение кода
    /// 3. Тип модальности (модальная или не модальная)
    /// </summary>
    public struct GCodeTemplate : IEquatable<GCodeTemplate>
    {
        #region Свойства

        /// <summary>
        /// Буква кода ("G" или "M")
        /// G-коды управляют движением и режимами станка
        /// M-коды управляют вспомогательными функциями (шпиндель, охлаждение и т.д.)
        /// </summary>
        public string Letter { get; }

        /// <summary>
        /// Числовое значение кода (0, 1, 2, 3...)
        /// Определяет конкретную команду внутри буквы
        /// </summary>
        public int Number { get; }

        /// <summary>
        /// Тип модальности команды
        /// Определяет, как долго действует команда
        /// </summary>
        public CommandModality Modality { get; }

        /// <summary>
        /// Полное строковое представление кода (например, "G1", "M3")
        /// </summary>
        public string FullCode => $"{Letter}{Number}";

        #endregion

        #region Конструктор

        /// <summary>
        /// Создать новый шаблон G/M кода
        /// </summary>
        /// <param name="letter">Буква кода (G или M)</param>
        /// <param name="number">Числовое значение кода</param>
        /// <param name="modality">Тип модальности команды (по умолчанию Modal)</param>
        public GCodeTemplate(string letter, int number, CommandModality modality = CommandModality.Modal)
        {
            Letter = letter?.ToUpper() ?? string.Empty;
            Number = number;
            Modality = modality;
        }

        #endregion

        #region Переопределения

        /// <summary>
        /// Сравнение с другим GCodeTemplate
        /// </summary>
        public bool Equals(GCodeTemplate other) => Letter == other.Letter && Number == other.Number;

        /// <summary>
        /// Сравнение с объектом
        /// </summary>
        public override bool Equals(object? obj) => obj is GCodeTemplate other && Equals(other);

        /// <summary>
        /// Получить хэш-код
        /// </summary>
        public override int GetHashCode() => HashCode.Combine(Letter, Number);

        /// <summary>
        /// Оператор равенства
        /// </summary>
        public static bool operator ==(GCodeTemplate left, GCodeTemplate right) => left.Equals(right);

        /// <summary>
        /// Оператор неравенства
        /// </summary>
        public static bool operator !=(GCodeTemplate left, GCodeTemplate right) => !(left == right);

        /// <summary>
        /// Строковое представление кода
        /// </summary>
        public override string ToString() => FullCode;

        #endregion

        #region Статические методы

        /// <summary>
        /// Парсинг строки в шаблон G/M кода
        /// </summary>
        /// <param name="code">Строка для парсинга (например, "G01", "M3")</param>
        /// <returns>GCodeTemplate или null если парсинг не удался</returns>
        public static GCodeTemplate? Parse(string? code)
        {
            if (string.IsNullOrWhiteSpace(code) || code.Length < 2)
                return null;

            code = code.Trim().ToUpper();
            string letter = code[0].ToString();

            if (letter != "G" && letter != "M")
                return null;

            return int.TryParse(code.Substring(1), out int number)
                ? new GCodeTemplate(letter, number)
                : null;
        }

        #endregion
    }
}