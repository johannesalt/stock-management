using Microsoft.EntityFrameworkCore;
using StockManagement.Data;
using StockManagement.Data.Models;

namespace StockManagement.Repositories.Materials
{
    public class MaterialRepository : Repository<Material>, IMaterialRepository
    {
        /// <summary>
        /// Initializes a new instance of the <see cref="MaterialRepository" /> class.
        /// </summary>
        /// <param name="context">Used to access the underlying storage.</param>
        public MaterialRepository(StockManagementContext context) : base(context)
        {
        }

        /// <inheritdoc />
        public async Task<int> CountAsync(CancellationToken cancellationToken = default)
        {
            int count = await _context.Materials.CountAsync(cancellationToken);
            return count;
        }

        /// <inheritdoc />
        public async Task<List<Material>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            List<Material> materials = await _context.Materials
                .OrderBy(material => material.Name)
                .ToListAsync(cancellationToken);
            return materials;
        }

        /// <inheritdoc />
        public async Task<List<Material>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            List<Material> materials = await _context.Materials
                .OrderBy(material => material.Id)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(cancellationToken);
            return materials;
        }

        /// <inheritdoc />
        public override async Task<Material?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            Material? material = await FindAsync(m => m.Id == id, cancellationToken);
            return material;
        }

        /// <inheritdoc />
        public async Task<List<Material>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken cancellationToken = default)
        {
            List<Material> materials = new List<Material>();
            foreach (int[] chunk in ids.Chunk(500))
            {
                materials.AddRange(await _context.Materials
                    .Where(material => chunk.Contains(material.Id))
                    .ToListAsync(cancellationToken));
            }

            return materials;
        }

        /// <inheritdoc />
        public async Task<Material?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            Material? material = await FindAsync(m => m.Name == name, cancellationToken);
            return material;
        }
    }
}