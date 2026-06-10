using System;
using System.Collections.Generic;
using static System.Net.Mime.MediaTypeNames;

public interface IService
{
    T GetService<T>() where T : class;
}