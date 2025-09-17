using System.Collections.Generic;
using System.Linq;

namespace WebMVCR1.Models
{
  /// <summary>
  /// Репозиторий для управления данными о персонах в памяти
  /// </summary>
  public class PersonRepository
  {
    /// <summary>
    /// Внутренний список для хранения персон
    /// </summary>
    private readonly List<Person> _persons = new List<Person>();

    /// <summary>
    /// Статический счетчик для автоматического присвоения ID
    /// </summary>
    private static int _nextId = 1;

    /// <summary>
    /// Количество персон в репозитории
    /// </summary>
    public int NumberOfPerson => _persons.Count;

    /// <summary>
    /// Получить всех персон
    /// </summary>
    public IEnumerable<Person> GetAllResponses => _persons;

    /// <summary>
    /// Добавить новую персону в репозиторий
    /// </summary>
    /// <param name="person">Персона для добавления</param>
    public void AddResponse(Person person)
    {
      // Присваиваем уникальный ID
      person.Id = _nextId++;
      _persons.Add(person);
    }

    /// <summary>
    /// Найти персону по ID
    /// </summary>
    /// <param name="id">ID персоны</param>
    /// <returns>Персона или null, если не найдена</returns>
    public Person? GetPersonById(int id)
    {
      return _persons.FirstOrDefault(p => p.Id == id);
    }

    /// <summary>
    /// Удалить персону по ID
    /// </summary>
    /// <param name="id">ID персоны для удаления</param>
    /// <returns>True если удаление успешно, false если персона не найдена</returns>
    public bool DeletePerson(int id)
    {
      var person = GetPersonById(id);
      if (person != null)
      {
        _persons.Remove(person);
        return true;
      }
      return false;
    }

    /// <summary>
    /// Обновить данные персоны
    /// </summary>
    /// <param name="person">Обновленные данные персоны</param>
    /// <returns>True если обновление успешно, false если персона не найдена</returns>
    public bool UpdatePerson(Person person)
    {
      var existing = GetPersonById(person.Id);
      if (existing == null) return false;
      existing.FirstName = person.FirstName;
      existing.LastName = person.LastName;
      existing.Age = person.Age;
      existing.Phone = person.Phone;
      existing.Email = person.Email;
      return true;
    }
  }
}
