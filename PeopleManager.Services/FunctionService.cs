using Microsoft.EntityFrameworkCore;
using PeopleManager.Model;
using PeopleManager.Repository;

namespace PeopleManager.Services
{
    public class FunctionService(PeopleManagerDbContext dbContext)
    {
        //Find (lijst)
        public async Task<IList<Function>> Find()
        {
            var functions = await dbContext.Functions
                .ToListAsync();

            return functions;
        }

        //Get (één)
        public async Task<Function?> Get(int id)
        {
            var function = await dbContext.Functions
                .FirstOrDefaultAsync(f => f.Id == id);

            return function;
        }


        //Create
        public async Task<Function?> Create(Function function)
        {
            dbContext.Functions.Add(function);
            await dbContext.SaveChangesAsync();
            return await Get(function.Id);
        }

        //Update
        public async Task<Function?> Update(int id, Function updatedFunction)
        {
            var existingFunction = await dbContext.Functions.FirstOrDefaultAsync(f => f.Id == id);
            if (existingFunction == null)
            {
                return null;
            }

            existingFunction.Name = updatedFunction.Name;

            await dbContext.SaveChangesAsync();

            return await Get(existingFunction.Id);
        }

        //Delete
        public async Task Delete(int id)
        {
            var functions = await dbContext.Functions.FirstOrDefaultAsync(f => f.Id == id);

            if (functions == null)
            {
                return;
            }

            dbContext.Functions.Remove(functions);
            await dbContext.SaveChangesAsync();
        }
    }
}
