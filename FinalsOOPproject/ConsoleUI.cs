using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using Spectre.Console;

namespace FinalsOOPproject
{
	public static class ConsoleUI
	{
		public static void DrawHeader(string title)
		{
			AnsiConsole.Clear();

			var figletFont = TryLoadDiplomaFont();

			var figlet = (figletFont != null
					? new FigletText(figletFont, title)
					: new FigletText(title))
				.Centered()
				.Color(Color.LightSkyBlue1);

			var panel = new Panel(figlet)
				.Border(BoxBorder.Double)
				.BorderStyle(new Style(Color.DeepSkyBlue1))
				.Padding(1, 0)
				.Header($"[bold lightgoldenrod1]{Markup.Escape(title)}[/]")
				.HeaderAlignment(Justify.Center);

			var pulseColors = new[]
			{
				Color.DeepSkyBlue1,
				Color.CadetBlue,
				Color.LightSkyBlue1,
				Color.DeepSkyBlue1
			};

			foreach (var color in pulseColors)
			{
				panel.BorderStyle = new Style(color);
				AnsiConsole.Clear();
				AnsiConsole.Write(panel);
				Thread.Sleep(40);
			}

			AnsiConsole.WriteLine();
		}

		private static FigletFont? TryLoadDiplomaFont()
		{
			try
			{
				var fontPath = Path.Combine(AppContext.BaseDirectory, "Fonts", "diploma.flf");
				if (File.Exists(fontPath))
				{
					return FigletFont.Load(fontPath);
				}
			}
			catch
			{
				// Ignore and fall back to default font
			}

			return null;
		}

		public static void Info(string message)
		{
			WriteStatus("[ i ]", "steelblue1", message);
		}

		public static void Success(string message)
		{
			WriteStatus("[ ok ]", "springgreen2", message);
		}

		public static void Warn(string message)
		{
			WriteStatus("[ ! ]", "khaki1", message);
		}

		public static void Error(string message)
		{
			WriteStatus("[ x ]", "lightcoral", message);
		}

		private static void WriteStatus(string prefix, string color, string message)
		{
			string escapedMessage = Markup.Escape(message ?? string.Empty);
			string escapedPrefix = Markup.Escape(prefix ?? string.Empty);
			AnsiConsole.MarkupLine($"[{color}]{escapedPrefix}[/] {escapedMessage}");
		}

		public static string Prompt(string label, bool required = true)
		{
			string escapedLabel = Markup.Escape(label);
			var prompt = new TextPrompt<string>($"[white]{escapedLabel}[/]:")
				.PromptStyle("white")
				.AllowEmpty();

			if (required)
			{
				prompt.Validate(input =>
					!string.IsNullOrWhiteSpace(input)
						? ValidationResult.Success()
						: ValidationResult.Error("[red]Please enter a value.[/]"));
			}

			string result = AnsiConsole.Prompt(prompt) ?? string.Empty;
			return result.Trim();
		}

		public static int PromptInt(string label, int min = int.MinValue, int max = int.MaxValue)
		{
			string escapedLabel = Markup.Escape(label);
			var prompt = new TextPrompt<int>($"[white]{escapedLabel}[/]:")
				.PromptStyle("white")
				.ValidationErrorMessage($"[red]Enter a number between {min} and {max}.[/]")
				.Validate(value =>
					value >= min && value <= max
						? ValidationResult.Success()
						: ValidationResult.Error($"[red]Enter a number between {min} and {max}.[/]"));

			return AnsiConsole.Prompt(prompt);
		}

		public static string Menu(string title, params (string Key, string Label)[] options)
		{
			if (options == null || options.Length == 0)
			{
				return string.Empty;
			}

			DrawHeader(title);

			var prompt = new SelectionPrompt<(string Key, string Label)>()
				.Title($"[bold plum3]{Markup.Escape(title)}[/]")
				.MoreChoicesText("[grey]Use arrow keys to move and Enter to choose[/]")
				.HighlightStyle(new Style(Color.Black, Color.PaleTurquoise1))
				.UseConverter(opt => $"[yellow][[{opt.Key}]][/]| {opt.Label}");

			prompt.AddChoices(options);

			var selected = AnsiConsole.Prompt(prompt);
			return selected.Key;
		}

	public static void PrintTable<T>(IEnumerable<T> items, params (string Header, Func<T, string> Selector)[] columns)
	{
		var list = items.ToList();
		if (list.Count == 0)
		{
			Warn("No items to display.");
			return;
		}

		// Create table with solid borders
		var table = new Table();
		table.Border(TableBorder.Heavy);

		// Add columns with header styling
		foreach (var column in columns)
		{
			table.AddColumn(new TableColumn(new Markup($"[darkcyan]{column.Header}[/]")));
		}

		// Add rows
		foreach (var item in list)
		{
			var row = columns.Select(c => c.Selector(item) ?? string.Empty).ToArray();
			table.AddRow(row);
		}

		// Render the table
		AnsiConsole.Write(table);
	}

	public static int MenuWithArrowKeys(string title, params (string Key, string Label)[] options)
	{
		if (options == null || options.Length == 0)
		{
			return -1;
		}

		int selectedIndex = 0;
		ConsoleKey key;

		do
		{
			DrawHeader(title);
			RenderMenuOptions(options, selectedIndex);
			Info("Use ↑/↓ to navigate · Enter to select · Esc to cancel");

			var keyInfo = Console.ReadKey(true);
			key = keyInfo.Key;

			if (key == ConsoleKey.UpArrow)
			{
				selectedIndex = (selectedIndex - 1 + options.Length) % options.Length;
			}
			else if (key == ConsoleKey.DownArrow)
			{
				selectedIndex = (selectedIndex + 1) % options.Length;
			}

		} while (key != ConsoleKey.Enter && key != ConsoleKey.Escape);

		return key == ConsoleKey.Escape ? -1 : selectedIndex;
	}

	private static void RenderMenuOptions((string Key, string Label)[] options, int selectedIndex)
	{
		var builder = new StringBuilder();
		for (int i = 0; i < options.Length; i++)
		{
			bool isSelected = i == selectedIndex;
			string prefix = isSelected ? "[black on mediumturquoise]>[/]" : "[dim] [/]";
			string key = $"[yellow][[{Markup.Escape(options[i].Key)}]][/]";
			string label = isSelected
				? $"[bold white]{Markup.Escape(options[i].Label)}[/]"
				: $"[silver]{Markup.Escape(options[i].Label)}[/]";

			builder.AppendLine($"{prefix} {key} {label}");
		}

		var panel = new Panel(new Markup(builder.ToString()))
			.Border(BoxBorder.Rounded)
			.BorderStyle(new Style(Color.MediumTurquoise))
			.Padding(2, 1);

		AnsiConsole.Write(panel);
		AnsiConsole.WriteLine();
	}

   }
}


	
