using Microsoft.EntityFrameworkCore;
using PeopleManager.Model;
using PeopleManager.Repository;

namespace PeopleManager.Services
{
    public class PersonService(PeopleManagerDbContext dbContext)
    {
        //Find (lijst)
        public async Task<IList<Person>> Find()
        {
            var people = await dbContext.People
                .Include(p => p.Function)
                .ToListAsync();

            return people;
        }

        //Get (één)
        public async Task<Person?> Get(int id)
        {
            var person = await dbContext.People
                .Include(p => p.Function)
                .FirstOrDefaultAsync(p => p.Id == id);

            return person;
        }


        //Create
        public async Task<Person?> Create(Person person)
        {
            dbContext.People.Add(person);
            await dbContext.SaveChangesAsync();
            return await Get(person.Id);
        }

        //Update
        public async Task<Person?> Update(int id, Person updatedPerson)
        {
            var existingPerson = await dbContext.People.FirstOrDefaultAsync(p => p.Id == id);
            if (existingPerson == null)
            {
                return null;
            }

            existingPerson.FirstName = updatedPerson.FirstName;
            existingPerson.LastName = updatedPerson.LastName;
            existingPerson.Email = updatedPerson.Email;
            existingPerson.FunctionId = updatedPerson.FunctionId;

            await dbContext.SaveChangesAsync();

            return await Get(existingPerson.Id);
        }

        //Delete
        public async Task Delete(int id)
        {
            var person = await dbContext.People.FirstOrDefaultAsync(p => p.Id == id);

            if (person == null)
            {
                return;
            }

            dbContext.People.Remove(person);
            await dbContext.SaveChangesAsync();

        }
    }
}
