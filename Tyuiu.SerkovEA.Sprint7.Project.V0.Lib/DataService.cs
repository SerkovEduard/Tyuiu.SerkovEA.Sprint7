using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Tyuiu.SerkovEA.Sprint7.Project.V0.Lib
{
    public class DataService
    {
        // Чтение из CSV
        public List<VideoClip> LoadFromCsv(string path)
        {
            List<VideoClip> clips = new List<VideoClip>();
            if (!File.Exists(path)) return clips;

            string[] lines = File.ReadAllLines(path);
            for (int i = 1; i < lines.Length; i++) // Пропускаем заголовок
            {
                string[] parts = lines[i].Split(';');
                if (parts.Length >= 7)
                {
                    clips.Add(new VideoClip
                    {
                        Code = parts[0],
                        Date = parts[1],
                        Duration = double.Parse(parts[2]),
                        Topic = parts[3],
                        Cost = double.Parse(parts[4]),
                        ActorName = parts[5],
                        ActorRole = parts[6]
                    });
                }
            }
            return clips;
        }

        // Сохранение в CSV
        public void SaveToCsv(string path, List<VideoClip> clips)
        {
            List<string> lines = new List<string>();
            lines.Add("Код;Дата;Длительность;Тема;Стоимость;Актер;Амплуа"); // Заголовок

            foreach (var clip in clips)
            {
                lines.Add($"{clip.Code};{clip.Date};{clip.Duration};{clip.Topic};{clip.Cost};{clip.ActorName};{clip.ActorRole}");
            }
            File.WriteAllLines(path, lines);
        }

        // Статистика
        public double GetTotalCost(List<VideoClip> clips) => clips.Sum(c => c.Cost);
        public double GetAverageDuration(List<VideoClip> clips) => clips.Average(c => c.Duration);
        public double GetMaxCost(List<VideoClip> clips) => clips.Max(c => c.Cost);
        public double GetMinCost(List<VideoClip> clips) => clips.Min(c => c.Cost);

        // Поиск и фильтрация
        public List<VideoClip> SearchByTopic(List<VideoClip> clips, string topic)
        {
            return clips.Where(c => c.Topic.Contains(topic, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        // Сортировка
        public List<VideoClip> SortByCost(List<VideoClip> clips, bool ascending = true)
        {
            return ascending ? clips.OrderBy(c => c.Cost).ToList() : clips.OrderByDescending(c => c.Cost).ToList();
        }
    }
}