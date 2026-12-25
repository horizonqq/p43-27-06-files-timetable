static class TimetableFile
{
    // Условие: README.md, пункт 2.
    public static List<Lesson> Load(string path)
    {
        List<Lesson> lessons = new List<Lesson>();
        if (!File.Exists(path))
            return lessons;

        string[] lines = File.ReadAllLines(path);
        for (int i = 1; i < lines.Length; i++)   // строка 0 — заголовок
        {
            Lesson? lesson = LessonParser.ParseLine(lines[i]);
            if (lesson != null)
                lessons.Add(lesson);
        }

        return lessons;
    }

    // Условие: README.md, пункт 3.
    public static List<int> BadLines(string path)
    {
        List<int> bad = new List<int>();
        if (!File.Exists(path))
            return bad;

        string[] lines = File.ReadAllLines(path);
        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrWhiteSpace(lines[i]))
                continue;                        // пустая строка — не ошибка

            if (LessonParser.ParseLine(lines[i]) == null)
                bad.Add(i + 1);                  // номера строк считаются с 1
        }

        return bad;
    }
}