using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using ElectronicDeanate.DAL.Interfaces;

namespace ElectronicDeanate.DAL
{
    public class FileRepository<T> : IRepository<T> where T : class
    {
        private readonly string _filePath;
        private readonly Func<T, Guid> _getId;
        private List<T> _items = new List<T>();
        private readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions { WriteIndented = true };

        public FileRepository(string filePath, Func<T, Guid> getId)
        {
            _filePath = filePath;
            _getId = getId ?? throw new ArgumentNullException(nameof(getId));
            Load();
        }

        private void Load()
        {
            try
            {
                if (File.Exists(_filePath))
                {
                    var json = File.ReadAllText(_filePath);
                    _items = JsonSerializer.Deserialize<List<T>>(json, _jsonOptions) ?? new List<T>();
                }
                else
                {
                    _items = new List<T>();
                }
            }
            catch (Exception ex)
            {
                throw new DataAccessException($"Error loading {_filePath}: {ex.Message}", ex);
            }
        }

        public IEnumerable<T> GetAll() => _items.ToList();

        public T? GetById(Guid id) => _items.FirstOrDefault(i => _getId(i) == id);

        public void Add(T entity)
        {
            if (entity == null) throw new DataAccessException("Entity is null.");
            if (_items.Any(i => _getId(i) == _getId(entity)))
                throw new DataAccessException("Entity with same id already exists.");
            _items.Add(entity);
            Save();
        }

        public void Update(T entity)
        {
            if (entity == null) throw new DataAccessException("Entity is null.");
            var id = _getId(entity);
            var idx = _items.FindIndex(i => _getId(i) == id);
            if (idx < 0) throw new DataAccessException("Entity not found.");
            _items[idx] = entity;
            Save();
        }

        public void Delete(Guid id)
        {
            var item = GetById(id);
            if (item == null) throw new DataAccessException("Entity not found.");
            _items.Remove(item);
            Save();
        }

        public void Save()
        {
            try
            {
                var dir = Path.GetDirectoryName(_filePath);
                if (!string.IsNullOrWhiteSpace(dir) && !Directory.Exists(dir))
                    Directory.CreateDirectory(dir);
                var json = JsonSerializer.Serialize(_items, _jsonOptions);
                File.WriteAllText(_filePath, json);
            }
            catch (Exception ex)
            {
                throw new DataAccessException($"Error saving {_filePath}: {ex.Message}", ex);
            }
        }
    }
}
