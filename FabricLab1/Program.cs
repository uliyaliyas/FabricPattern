using System;

class Program
{
    static void Main()
    {
        ICacheFactory creator = new RedisCacheFactory();
        ICacheService redis = creator.Create();

        creator = new MemcachedCacheFactory();
        ICacheService memcached = creator.Create();

        creator = new InMemoryCacheFactory();
        ICacheService memory = creator.Create();

        creator = new HazelcastCacheFactory();
        ICacheService hazelcast = creator.Create();

        redis.Store("key1", "value1");
        memcached.Store("key2", "value2");
        memory.Store("key3", "value3");
        hazelcast.Store("key4", "value4");
    }
}

interface ICacheService
{
    void Store(string key, string value);
}

interface ICacheFactory
{
    ICacheService Create();
}

class RedisCacheService : ICacheService
{
    public void Store(string key, string value) => Console.WriteLine($"Redis stored: {key}");
}

class MemcachedCacheService : ICacheService
{
    public void Store(string key, string value) => Console.WriteLine($"Memcached stored: {key}");
}

class InMemoryCacheService : ICacheService
{
    public void Store(string key, string value) => Console.WriteLine($"InMemory stored: {key}");
}

class HazelcastCacheService : ICacheService
{
    public void Store(string key, string value) => Console.WriteLine($"Hazelcast stored: {key}");
}

class RedisCacheFactory : ICacheFactory
{
    public ICacheService Create() => new RedisCacheService();
}

class MemcachedCacheFactory : ICacheFactory
{
    public ICacheService Create() => new MemcachedCacheService();
}

class InMemoryCacheFactory : ICacheFactory
{
    public ICacheService Create() => new InMemoryCacheService();
}

class HazelcastCacheFactory : ICacheFactory
{
    public ICacheService Create() => new HazelcastCacheService();
}