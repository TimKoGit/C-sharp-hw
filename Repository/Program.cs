using System;
using System.Collections.Generic;


public interface IEntity
{
    int Id { get; }
}


public class Repository<T> where T : IEntity
{
    private readonly Dictionary<int, T> _buffer = new();

    public int Count => _buffer.Count;

    public void Add(T item)
    {
        if (_buffer.ContainsKey(item.Id))
            throw new InvalidOperationException("Item already exists");

        _buffer[item.Id] = item;
    }

    public bool Remove(int id)
    {
        return _buffer.Remove(id);
    }

    public T? GetById(int id)
    {
        if (_buffer.ContainsKey(id))
            return _buffer[id];

        return default;
    }

    public IReadOnlyList<T> GetAll()
    {
        return new List<T>(_buffer.Values);
    }

    public IReadOnlyList<T> Find(Predicate<T> predicate)
    {
        var result = new List<T>();

        foreach (var item in _buffer.Values)
        {
            if (predicate(item))
                result.Add(item);
        }

        return result;
    }
}


public class Product : IEntity
{
    public int Id { get; init; }
    public string Name { get; init; } = "";
    public int Price { get; init; }
}


public class User : IEntity {
    public int Id { get; init; }
    public string Name { get; init; } = "";
    public int Height { get; init; }
}


class Program
{
    static void Main(string[] args)
    {
        var productRepository = new Repository<Product>();

        productRepository.Add(new Product { Id = 0, Name = "Orange", Price = 120 });
        productRepository.Add(new Product { Id = 1, Name = "Apple", Price = 110 });
        productRepository.Add(new Product { Id = 2, Name = "Banana", Price = 115 });

        var product = productRepository.GetById(1);
        Console.WriteLine(product?.Name);

        var affordable = productRepository.Find(p => p.Price < 116);
        Console.WriteLine("Affordable products:");
        foreach (var p in affordable)
            Console.WriteLine(p.Name);

        try
        {
            productRepository.Add(new Product { Id = 1, Name = "Apple2", Price = 222 });
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine(ex.Message);
        }

        bool removed = productRepository.Remove(2);
        Console.WriteLine($"Deleting successful: {removed}");


        var userRepository = new Repository<User>();

        userRepository.Add(new User { Id = 1, Name = "Theodor", Height = 167 });
        userRepository.Add(new User { Id = 2, Name = "George", Height = 176 });

        Console.WriteLine("Users:");
        foreach (var user in userRepository.GetAll())
            Console.WriteLine(user.Name);

        Console.WriteLine($"Number of users: {userRepository.Count}");
    }
}
