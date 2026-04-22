using Microsoft.EntityFrameworkCore;
using MvcComicsDocker.Data;
using MvcComicsDocker.Models;

namespace MvcComicsDocker.Repositories
{
    public class RepositoryComics
    {
        private ComicsContext context;
        public RepositoryComics(ComicsContext context)
        {
            this.context = context;
        }

        public async Task<List<Comic>> GetComicsAsync()
        {
            return await this.context.Comics.ToListAsync();
        }

        public async Task<int> GetMaxIdComicAsync()
        {
            return await this.context.Comics.MaxAsync(x => x.IdComic)+1;
        }
        public async Task InsertarComicAsync(string nombre, string imagen)
        {
            int id = await this.GetMaxIdComicAsync();
            Comic comic = new Comic
            {
                IdComic = id,
                Nombre = nombre,
                Imagen = imagen
            };
            await this.context.Comics.AddAsync(comic);
            await this.context.SaveChangesAsync();
        }
    }
}
