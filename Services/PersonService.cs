using BTNX_Assesment.Models;

namespace BTNX_Assesment.Services;

public class PersonService
{
    private static Dictionary<int, Person> _people = new();
    private static int _nextId = 1;

    public PersonService()
    {
        if (_people.Count == 0)
        {
            _people[_nextId] = new Person { Id = _nextId, FirstName = "John", LastName = "Smith", Email = "john@example.com", PhoneNumber = "780-300-3234" };
            _nextId++;
        }
    }

    public List<Person> GetAllPeople()
    {
        return _people.Values.ToList();
    }

    public Person? GetPersonById(int id)
    {
        _people.TryGetValue(id, out var person);
        return person;
    }

    public Person CreatePerson(Person person)
    {
        person.Id = _nextId++;
        _people[person.Id] = person;
        return person;
    }

    public bool UpdatePerson(int id, Person person)
    {
        if (!_people.ContainsKey(id))
            return false;

        person.Id = id;
        _people[id] = person;
        return true;
    }
}
