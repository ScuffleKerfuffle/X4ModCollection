using X4XMLMaker.Interfaces;

typeof(IModGenerator).Assembly.GetTypes()
    .Where(t => typeof(IModGenerator).IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)
    .Select(t => Activator.CreateInstance(t) as IModGenerator)
    .ToList()
    .ForEach(g => g.GenerateXML());