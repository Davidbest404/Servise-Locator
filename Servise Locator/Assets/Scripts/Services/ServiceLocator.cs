using System;
using System.Collections.Generic;

public class ServiceLocator : IService
{
    private static ServiceLocator instance;
    public static ServiceLocator Instance
    {
        get
        {
            if (instance == null)
                instance = new ServiceLocator();
            return instance;
        }
        set => instance = value;
    }

    private readonly Dictionary<Type, object> services = new Dictionary<Type, object>();

    public void RegisterService<T>(T service) where T : class
    {
        var type = typeof(T);
        if (!services.ContainsKey(type))
            services.Add(type, service);
    }

    public T GetService<T>() where T : class
    {
        var type = typeof(T);
        if (services.TryGetValue(type, out var service))
            return service as T;

        throw new Exception($"Service {type.Name} not registered");
    }
}