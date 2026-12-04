using System;
using System.Collections.Generic;
using System.Text;
using SevenNineWorthy.Core;

namespace SevenNineWorthy.ConsoleHost
{
    public class ConsoleGameView : IGameView
    {
        public void ShowText(string text)
        {
            Console.WriteLine();
            foreach (var line in text.Split('\n'))
                ShowLine(line);
        }

        public void ShowMenu(string title, IReadOnlyList<MenuOption> options)
        {
            Console.WriteLine();
            Console.WriteLine($"-- {title} --", ConsoleColor.Cyan);
            foreach (var option in options)
                Write($"  [{option.Key}] {option.Label}", null, indent: 4);
            Console.Write("> ");
        }

        /// <summary>Picks how one line looks from how it starts.</summary>
        private static void ShowLine(string line)
        {
            if (line.StartsWith("== ") && line.EndsWith(" =="))
            {
                string bar = new string('=', Width);
                Write(bar, ConsoleColor.DarkGray);
                Write(line.Trim('=', ' ').ToUpperInvariant(), ConsoleColor.White);
                Write(bar, ConsoleColor.DarkGray);
                return;
            }

            ConsoleColor? color =
                line.StartsWith("Hostile:") ? ConsoleColor.Red :
                line.StartsWith("Survivor:") ? ConsoleColor.Green :
                line.StartsWith("Hazard:") ? ConsoleColor.Yellow :
                line.StartsWith("Zone ") || line.StartsWith("[") ? ConsoleColor.Cyan :
                (ConsoleColor?)null;

            Write(line, color);
        }

        /// <summary>Usable width: the window, capped at 100 columns; 80 when output is piped.</summary>
        private static int Width =>
            Console.IsOutputRedirected ? 80 : Math.Max(40, Math.Min(Console.WindowWidth - 1, 100));

        /// <summary>Writes one line, wrapped to Width, in a color if one is given and output is a real terminal.</summary>
        private static void Write(string text, ConsoleColor? color, int indent = 2)
        {
            bool useColor = color.HasValue && !Console.IsOutputRedirected;
            if (useColor) Console.ForegroundColor = color.Value;
            WriteWrapped(text, indent);
            if (useColor) Console.ResetColor();
        }

        /// <summary>
        /// Breaks text into lines no wider than Width, at spaces. Keeps the line's own leading
        /// spaces, and indents continuation lines by <paramref name="indent"/> more.
        /// </summary>
        private static void WriteWrapped(string text, int indent)
        {
            int lead = text.Length - text.TrimStart().Length;
            var line = new StringBuilder(new string(' ', lead));
            bool atStart = true;

            foreach (var word in text.TrimStart().Split(' '))
            {
                if (!atStart && line.Length + 1 + word.Length > Width)
                {
                    Console.WriteLine(line.ToString());
                    line.Clear().Append(' ', lead + indent);
                    atStart = true;
                }
                if (!atStart) line.Append(' ');
                line.Append(word);
                atStart = false;
            }
            Console.WriteLine(line.ToString());
        }
    }
}
