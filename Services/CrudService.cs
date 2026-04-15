using OOP3.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using OOP3.Models;

namespace OOP3.Services;

public abstract class CrudService<T> where T : BaseEntity
{
    protected List<T> items = new();

    public virtual void Add(T entity) => items.Add(entity);
    public virtual void Update(T entity)
    {
        var index = items.FindIndex(x => x.Id == entity.Id);
        if (index != -1) items[index] = entity;
    }
    public virtual void Delete(int id) => items.RemoveAll(x => x.Id == id);
    public virtual T GetById(int id) => items.FirstOrDefault(x => x.Id == id);
    public virtual List<T> GetAll() => items;
    public virtual void AddRange(List<T> list) => items.AddRange(list);
}