using StockManagement.Data.Models;
using StockManagement.Repositories.Materials;

namespace StockManagement.Services.Materials
{
    public class MaterialService : IMaterialService
    {
        /// <summary>
        /// Used to add, retrieve or update materials.
        /// </summary>
        private readonly IMaterialRepository _repository;

        /// <summary>
        /// Initializes a new instance of the <see cref="MaterialService" /> class.
        /// </summary>
        /// <param name="repository">Used to add, retrieve or update materials.</param>
        public MaterialService(IMaterialRepository repository)
        {
            _repository = repository;
        }

        /// <inheritdoc />
        public async Task<Material> AddAsync(Material material, CancellationToken cancellationToken = default)
        {
            if (string.IsNullOrEmpty(material.Name))
            {
                throw new InvalidDataException();
            }

            Material? existing = await GetByNameAsync(material.Name, cancellationToken);
            if (existing != null)
            {
                throw new InvalidDataException();
            }

            await _repository.AddAsync(material, cancellationToken);
            await _repository.SaveAsync(cancellationToken);
            return material;
        }

        /// <inheritdoc />
        public async Task<int> CountAsync(CancellationToken cancellationToken)
        {
            int count = await _repository.CountAsync(cancellationToken);
            return count;
        }

        /// <inheritdoc />
        public async Task<List<Material>> GetAllAsync(CancellationToken cancellationToken = default)
        {
            List<Material> materials = await _repository.GetAllAsync(cancellationToken);
            return materials;
        }

        /// <inheritdoc />
        public async Task<List<Material>> GetAllAsync(int pageNumber, int pageSize, CancellationToken cancellationToken = default)
        {
            List<Material> materials = await _repository.GetAllAsync(pageNumber, pageSize, cancellationToken);
            return materials;
        }

        /// <inheritdoc />
        public async Task<Material?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
        {
            return await _repository.GetByIdAsync(id, cancellationToken);
        }

        /// <inheritdoc />
        public async Task<Material?> GetByNameAsync(string name, CancellationToken cancellationToken = default)
        {
            return await _repository.GetByNameAsync(name, cancellationToken);
        }

        /// <inheritdoc />
        public async Task UpdateAsync(Material material, CancellationToken cancellationToken = default)
        {
            Material? entity = await GetByIdAsync(material.Id, cancellationToken);
            if (entity == null)
            {
                throw new EntityNotFoundException();
            }

            entity.Name = material.Name;

            _repository.Update(entity);
            await _repository.SaveAsync(cancellationToken);
        }
    }
}
