using Stage_2_Lesson_03_Homeworks.Models;
using System.Text.Json;

namespace Stage_2_Lesson_03_Homeworks.Services
{
    public class RespondentService
    {
        private readonly string _filePath = "respondents.json";

        public List<Person> GetAll()
        {
            if(!File.Exists(_filePath))
            {
                return new List<Person>();
            }

            var json = File.ReadAllText(_filePath);

            return JsonSerializer.Deserialize<List<Person>>(json) ?? new List<Person>();
        }

        public List<Person> SaveAll(List<Person> people)
        {
            var json = JsonSerializer.Serialize(people);
            File.WriteAllText(_filePath, json);
            return people;
        }
    }
}
