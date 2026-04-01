using CNCSS.Data;
using CNCSS.Logic;
using CNCSS.UI;

namespace CNCSS
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ConsoleRenderer.RenderHeader("G-Code File Parser");

            string filePath = "program.nc";
            //CreateTestFile(filePath);

            var parser = new GCodeParser();

            ConsoleRenderer.RenderInfo($"Обработка файла: {filePath}");
            ConsoleRenderer.RenderSeparator();

            parser.ProcessFile(filePath);

            var tempParser = new GCodeParser();

            for (int i = 0; i < parser.Commands.Count; i++)
            {
                var cmd = parser.Commands[i];
                var prevState = CloneStateBeforeCommand(parser, i);
                ConsoleRenderer.PrintLine(cmd.LineNumber, cmd.Comment, cmd, prevState, parser.State);
            }

            ConsoleRenderer.RenderSeparator();
            Console.WriteLine();

            ConsoleRenderer.RenderFinalState(parser.State);
            ConsoleRenderer.RenderStatistics(parser.Commands);
            ConsoleRenderer.RenderExitPrompt();
            Console.ReadKey();
        }

        static MachineState CloneStateBeforeCommand(GCodeParser parser, int commandIndex)
        {
            var tempParser = new GCodeParser();

            for (int i = 0; i < commandIndex && i < parser.Commands.Count; i++)
            {
                var cmd = parser.Commands[i];
                ReplayCommand(tempParser, cmd);
            }

            return tempParser.State;
        }

        static void ReplayCommand(GCodeParser parser, ParsedCommand cmd)
        {
            foreach (var gCode in cmd.GCodes)
                ApplyGCodeToState(parser.State, gCode.Number);

            foreach (var mCode in cmd.MCodes)
                ApplyMCodeToState(parser.State, mCode.Number);

            if (cmd.FeedRate.HasValue)
                parser.State.SetFeedRate(cmd.FeedRate.Value);

            if (cmd.SpindleSpeed.HasValue)
                parser.State.SetSpindleSpeed(cmd.SpindleSpeed.Value);

            if (cmd.ToolNumber.HasValue)
                parser.State.ToolNumber = cmd.ToolNumber;

            if (cmd.ToolLengthOffset.HasValue)
                parser.State.ToolLengthOffset = cmd.ToolLengthOffset;

            if (cmd.ToolRadiusOffset.HasValue)
                parser.State.ToolRadiusOffset = cmd.ToolRadiusOffset;

            if (cmd.X.HasValue || cmd.Y.HasValue || cmd.Z.HasValue ||
                cmd.A.HasValue || cmd.B.HasValue || cmd.C.HasValue)
            {
                parser.State.UpdatePosition(cmd.X, cmd.Y, cmd.Z, cmd.A, cmd.B, cmd.C);
            }
        }

        static void ApplyGCodeToState(MachineState state, int number)
        {
            if (number == 90) state.SetCoordinateMode(true);
            else if (number == 91) state.SetCoordinateMode(false);
            else if (number == 20) state.SetUnits(false);
            else if (number == 21) state.SetUnits(true);
            else if (number >= 54 && number <= 59)
                state.SetCoordinateSystem(GCodeRegistry.GetGCode(number) ?? state.CurrentCoordinateSystem);
            else if (number >= 17 && number <= 19)
                state.SetPlane(GCodeRegistry.GetGCode(number) ?? state.CurrentPlane);
            else if (number >= 40 && number <= 42)
                state.SetCutterCompensation(GCodeRegistry.GetGCode(number) ?? state.CutterCompensation);
            else if (number == 43 || number == 44 || number == 49)
                state.SetToolLengthCompensation(GCodeRegistry.GetGCode(number) ?? state.ToolLengthCompensation);
            else if (number >= 0 && number <= 3)
                state.SetMotionMode(GCodeRegistry.GetGCode(number) ?? state.CurrentMotionMode);
        }

        static void ApplyMCodeToState(MachineState state, int number)
        {
            if (number == 3) state.SetSpindle(true, true);
            else if (number == 4) state.SetSpindle(true, false);
            else if (number == 5) state.SetSpindle(false);
            else if (number == 7 || number == 8) state.SetCoolant(true);
            else if (number == 9) state.SetCoolant(false);
        }

        static void CreateTestFile(string filePath)
        {
            var content = """
                ; Тестовая программа ЧПУ
                G21 G90 G17 G54
                G0 X0 Y0 Z5
                M3 S1500
                G1 Z-1 F100
                G41 G1 X50 Y0 D1 F200
                X50 Y50
                X0 Y50
                X0 Y0
                G91 X10 Y10
                G90 X50 Y50
                G40 G90 X0 Y0 F200
                G49 Z5
                G0 Z10
                M5 M9
                M30
                """;

            File.WriteAllText(filePath, content);
        }
    }
}