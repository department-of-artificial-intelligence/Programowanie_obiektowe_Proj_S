using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ComputerServiceNetwork.DAL {
    public class InMemoryRepository<T> : IRepository<T> where T : class {
        private readonly List<T> _items = new List<T>();
        private readonly Func<T, int> _idSelector;

        public InMemoryRepository(Func<T, int> idSelector) {
            _idSelector = idSelector;
        }

        public IEnumerable<T> GetAll() => _items.ToList();

        public T? GetById(int id) => _items.FirstOrDefault(item => _idSelector(item) == id);

        public void Add(T entity) {
            if (GetById(_idSelector(entity)) != null) {
                throw new InvalidOperationException($"Entity with ID {_idSelector(entity)} already exists.");
            }
            _items.Add(entity);
        }

        public void Update(T entity) {
            var id = _idSelector(entity);
            var index = _items.FindIndex(item => _idSelector(item) == id);
            if (index >= 0) {
                _items[index] = entity;
            }
        }

        public void Delete(int id) {
            var entity = GetById(id);
            if (entity != null) {
                _items.Remove(entity);
            }
        }
    }
}
