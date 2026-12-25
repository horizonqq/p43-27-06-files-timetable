static class LessonParser
{
    // Условие: README.md, пункт 1.
    public static Lesson? ParseLine(string line)
    {
        string[] parts = line.Split(';');
        if (parts.Length != 4)
            return null;

        // int.TryParse сам пропускает пробелы вокруг числа
        if (!int.TryParse(parts[0], out int day) || day < 1 || day > 6)
            return null;
        if (!int.TryParse(parts[1], out int pair) || pair < 1 || pair > 6)
            return null;

        string subject = parts[2].Trim();
        string room = parts[3].Trim();
        if (subject == "" || room == "")
            return null;

        return new Lesson(day, pair, subject, room);
    }
}