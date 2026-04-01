namespace CNCSS.Data
{
    /// <summary>
    /// Реестр всех G и M кодов, а также параметров
    /// Содержит все стандартные команды ЧПУ в виде статических полей
    /// </summary>
    public static class GCodeRegistry
    {
        #region Буквы кодов

        /// <summary>Буква для G-кодов (управление движением и режимами)</summary>
        public const string LETTER_G = "G";

        /// <summary>Буква для M-кодов (вспомогательные функции)</summary>
        public const string LETTER_M = "M";

        #endregion

        #region G-коды: Движение

        /// <summary>Быстрое позиционирование (модальная)</summary>
        public static readonly GCodeTemplate G0 = new(LETTER_G, 0, CommandModality.Modal);

        /// <summary>Линейная интерполяция, рабочая подача (модальная)</summary>
        public static readonly GCodeTemplate G1 = new(LETTER_G, 1, CommandModality.Modal);

        /// <summary>Круговая интерполяция по часовой стрелке (модальная)</summary>
        public static readonly GCodeTemplate G2 = new(LETTER_G, 2, CommandModality.Modal);

        /// <summary>Круговая интерполяция против часовой стрелки (модальная)</summary>
        public static readonly GCodeTemplate G3 = new(LETTER_G, 3, CommandModality.Modal);

        /// <summary>Выдержка времени (не модальная)</summary>
        public static readonly GCodeTemplate G4 = new(LETTER_G, 4, CommandModality.NonModal);

        #endregion

        #region G-коды: Единицы измерения

        /// <summary>Единицы измерения: дюймы (модальная)</summary>
        public static readonly GCodeTemplate G20 = new(LETTER_G, 20, CommandModality.Modal);

        /// <summary>Единицы измерения: миллиметры (модальная)</summary>
        public static readonly GCodeTemplate G21 = new(LETTER_G, 21, CommandModality.Modal);

        #endregion

        #region G-коды: Режим координат

        /// <summary>Абсолютные координаты (модальная)</summary>
        public static readonly GCodeTemplate G90 = new(LETTER_G, 90, CommandModality.Modal);

        /// <summary>Относительные координаты (модальная)</summary>
        public static readonly GCodeTemplate G91 = new(LETTER_G, 91, CommandModality.Modal);

        #endregion

        #region G-коды: Плоскости дуг

        /// <summary>Рабочая плоскость: XY (модальная)</summary>
        public static readonly GCodeTemplate G17 = new(LETTER_G, 17, CommandModality.Modal);

        /// <summary>Рабочая плоскость: XZ (модальная)</summary>
        public static readonly GCodeTemplate G18 = new(LETTER_G, 18, CommandModality.Modal);

        /// <summary>Рабочая плоскость: YZ (модальная)</summary>
        public static readonly GCodeTemplate G19 = new(LETTER_G, 19, CommandModality.Modal);

        #endregion

        #region G-коды: Возврат в точку

        /// <summary>Возврат в первую референтную точку (не модальная)</summary>
        public static readonly GCodeTemplate G28 = new(LETTER_G, 28, CommandModality.NonModal);

        /// <summary>Возврат во вторую референтную точку (не модальная)</summary>
        public static readonly GCodeTemplate G30 = new(LETTER_G, 30, CommandModality.NonModal);

        #endregion

        #region G-коды: Коррекция радиуса инструмента

        /// <summary>Отмена коррекции радиуса (модальная)</summary>
        public static readonly GCodeTemplate G40 = new(LETTER_G, 40, CommandModality.Modal);

        /// <summary>Коррекция радиуса влево (модальная)</summary>
        public static readonly GCodeTemplate G41 = new(LETTER_G, 41, CommandModality.Modal);

        /// <summary>Коррекция радиуса вправо (модальная)</summary>
        public static readonly GCodeTemplate G42 = new(LETTER_G, 42, CommandModality.Modal);

        #endregion

        #region G-коды: Коррекция длины инструмента

        /// <summary>Коррекция длины положительная (модальная)</summary>
        public static readonly GCodeTemplate G43 = new(LETTER_G, 43, CommandModality.Modal);

        /// <summary>Коррекция длины отрицательная (модальная)</summary>
        public static readonly GCodeTemplate G44 = new(LETTER_G, 44, CommandModality.Modal);

        /// <summary>Отмена коррекции длины (модальная)</summary>
        public static readonly GCodeTemplate G49 = new(LETTER_G, 49, CommandModality.Modal);

        #endregion

        #region G-коды: Системы координат

        /// <summary>Система координат 1 (модальная)</summary>
        public static readonly GCodeTemplate G54 = new(LETTER_G, 54, CommandModality.Modal);

        /// <summary>Система координат 2 (модальная)</summary>
        public static readonly GCodeTemplate G55 = new(LETTER_G, 55, CommandModality.Modal);

        /// <summary>Система координат 3 (модальная)</summary>
        public static readonly GCodeTemplate G56 = new(LETTER_G, 56, CommandModality.Modal);

        /// <summary>Система координат 4 (модальная)</summary>
        public static readonly GCodeTemplate G57 = new(LETTER_G, 57, CommandModality.Modal);

        /// <summary>Система координат 5 (модальная)</summary>
        public static readonly GCodeTemplate G58 = new(LETTER_G, 58, CommandModality.Modal);

        /// <summary>Система координат 6 (модальная)</summary>
        public static readonly GCodeTemplate G59 = new(LETTER_G, 59, CommandModality.Modal);

        #endregion

        #region G-коды: Циклы сверления

        /// <summary>Отмена цикла сверления (модальная)</summary>
        public static readonly GCodeTemplate G80 = new(LETTER_G, 80, CommandModality.Modal);

        /// <summary>Сверление (модальная)</summary>
        public static readonly GCodeTemplate G81 = new(LETTER_G, 81, CommandModality.Modal);

        /// <summary>Сверление с паузой (модальная)</summary>
        public static readonly GCodeTemplate G82 = new(LETTER_G, 82, CommandModality.Modal);

        /// <summary>Глубокое сверление (модальная)</summary>
        public static readonly GCodeTemplate G83 = new(LETTER_G, 83, CommandModality.Modal);

        /// <summary>Нарезание резьбы (модальная)</summary>
        public static readonly GCodeTemplate G84 = new(LETTER_G, 84, CommandModality.Modal);

        /// <summary>Растачивание (модальная)</summary>
        public static readonly GCodeTemplate G85 = new(LETTER_G, 85, CommandModality.Modal);

        #endregion

        #region M-коды: Управление программой

        /// <summary>Остановка программы (не модальная)</summary>
        public static readonly GCodeTemplate M0 = new(LETTER_M, 0, CommandModality.NonModal);

        /// <summary>Условная остановка программы (не модальная)</summary>
        public static readonly GCodeTemplate M1 = new(LETTER_M, 1, CommandModality.NonModal);

        /// <summary>Конец программы (не модальная)</summary>
        public static readonly GCodeTemplate M2 = new(LETTER_M, 2, CommandModality.NonModal);

        /// <summary>Конец программы с возвратом в начало (не модальная)</summary>
        public static readonly GCodeTemplate M30 = new(LETTER_M, 30, CommandModality.NonModal);

        #endregion

        #region M-коды: Шпиндель

        /// <summary>Шпиндель включён по часовой стрелке (модальная)</summary>
        public static readonly GCodeTemplate M3 = new(LETTER_M, 3, CommandModality.Modal);

        /// <summary>Шпиндель включён против часовой стрелки (модальная)</summary>
        public static readonly GCodeTemplate M4 = new(LETTER_M, 4, CommandModality.Modal);

        /// <summary>Шпиндель выключен (модальная)</summary>
        public static readonly GCodeTemplate M5 = new(LETTER_M, 5, CommandModality.Modal);

        #endregion

        #region M-коды: Смена инструмента

        /// <summary>Смена инструмента (не модальная)</summary>
        public static readonly GCodeTemplate M6 = new(LETTER_M, 6, CommandModality.NonModal);

        #endregion

        #region M-коды: Охлаждение

        /// <summary>Охлаждение туманом включено (модальная)</summary>
        public static readonly GCodeTemplate M7 = new(LETTER_M, 7, CommandModality.Modal);

        /// <summary>Охлаждение СОЖ включено (модальная)</summary>
        public static readonly GCodeTemplate M8 = new(LETTER_M, 8, CommandModality.Modal);

        /// <summary>Охлаждение выключено (модальная)</summary>
        public static readonly GCodeTemplate M9 = new(LETTER_M, 9, CommandModality.Modal);

        #endregion

        #region M-коды: Подпрограммы

        /// <summary>Вызов подпрограммы (не модальная)</summary>
        public static readonly GCodeTemplate M98 = new(LETTER_M, 98, CommandModality.NonModal);

        /// <summary>Возврат из подпрограммы (не модальная)</summary>
        public static readonly GCodeTemplate M99 = new(LETTER_M, 99, CommandModality.NonModal);

        #endregion

        #region Параметры: Координаты

        /// <summary>Параметр: Координата X</summary>
        public const string PARAM_X = "X";

        /// <summary>Параметр: Координата Y</summary>
        public const string PARAM_Y = "Y";

        /// <summary>Параметр: Координата Z</summary>
        public const string PARAM_Z = "Z";

        /// <summary>Параметр: Поворотная ось A</summary>
        public const string PARAM_A = "A";

        /// <summary>Параметр: Поворотная ось B</summary>
        public const string PARAM_B = "B";

        /// <summary>Параметр: Поворотная ось C</summary>
        public const string PARAM_C = "C";

        #endregion

        #region Параметры: Обработка

        /// <summary>Параметр: Подача (Feed rate)</summary>
        public const string PARAM_F = "F";

        /// <summary>Параметр: Скорость шпинделя (Speed)</summary>
        public const string PARAM_S = "S";

        /// <summary>Параметр: Номер инструмента (Tool)</summary>
        public const string PARAM_T = "T";

        #endregion

        #region Параметры: Коррекция

        /// <summary>Параметр: Корректор радиуса (Diameter)</summary>
        public const string PARAM_D = "D";

        /// <summary>Параметр: Корректор длины (Height)</summary>
        public const string PARAM_H = "H";

        #endregion

        #region Параметры: Дуги и циклы

        /// <summary>Параметр: Радиус дуги</summary>
        public const string PARAM_R = "R";

        /// <summary>Параметр: Центр дуги по X</summary>
        public const string PARAM_I = "I";

        /// <summary>Параметр: Центр дуги по Y</summary>
        public const string PARAM_J = "J";

        /// <summary>Параметр: Центр дуги по Z</summary>
        public const string PARAM_K = "K";

        #endregion

        #region Параметры: Прочие

        /// <summary>Параметр: Номер строки программы</summary>
        public const string PARAM_N = "N";

        /// <summary>Параметр: Параметр цикла/подпрограммы</summary>
        public const string PARAM_P = "P";

        #endregion

        #region Массивы всех кодов

        /// <summary>Все G-коды в одном массиве</summary>
        public static readonly GCodeTemplate[] AllGCodes =
        {
            G0, G1, G2, G3, G4,
            G20, G21, G90, G91,
            G17, G18, G19,
            G28, G30,
            G40, G41, G42,
            G43, G44, G49,
            G54, G55, G56, G57, G58, G59,
            G80, G81, G82, G83, G84, G85
        };

        /// <summary>Все M-коды в одном массиве</summary>
        public static readonly GCodeTemplate[] AllMCodes =
        {
            M0, M1, M2, M30,
            M3, M4, M5, M6,
            M7, M8, M9,
            M98, M99
        };

        /// <summary>Все параметры в одном массиве</summary>
        public static readonly string[] AllParameters =
        {
            PARAM_X, PARAM_Y, PARAM_Z,
            PARAM_A, PARAM_B, PARAM_C,
            PARAM_F, PARAM_S, PARAM_T,
            PARAM_D, PARAM_H,
            PARAM_R, PARAM_I, PARAM_J, PARAM_K,
            PARAM_N, PARAM_P
        };

        #endregion

        #region Вспомогательные методы

        /// <summary>
        /// Получить G-код по номеру
        /// </summary>
        /// <param name="number">Номер G-кода</param>
        /// <returns>GCodeTemplate или null если не найден</returns>
        public static GCodeTemplate? GetGCode(int number) => AllGCodes.FirstOrDefault(g => g.Number == number);

        /// <summary>
        /// Получить M-код по номеру
        /// </summary>
        /// <param name="number">Номер M-кода</param>
        /// <returns>GCodeTemplate или null если не найден</returns>
        public static GCodeTemplate? GetMCode(int number) => AllMCodes.FirstOrDefault(m => m.Number == number);

        /// <summary>
        /// Проверить, является ли код командой движения (G0, G1, G2, G3)
        /// </summary>
        /// <param name="code">Код для проверки</param>
        /// <returns>True если код движения</returns>
        public static bool IsMovementCode(GCodeTemplate? code)
        {
            if (!code.HasValue) return false;
            return code.Value.Letter == LETTER_G &&
                   (code.Value.Number == 0 || code.Value.Number == 1 ||
                    code.Value.Number == 2 || code.Value.Number == 3);
        }

        /// <summary>
        /// Проверить, является ли код командой дуги (G2, G3)
        /// </summary>
        /// <param name="code">Код для проверки</param>
        /// <returns>True если код дуги</returns>
        public static bool IsArcCode(GCodeTemplate? code)
        {
            if (!code.HasValue) return false;
            return code.Value.Letter == LETTER_G &&
                   (code.Value.Number == 2 || code.Value.Number == 3);
        }

        #endregion
    }
}