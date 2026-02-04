using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.ComponentModel.Composition.Hosting;
using System.ComponentModel.Composition.Primitives;
using System.Linq;

namespace CoreLibraries.ModuleSystem;

public class ModuleLoader
{
    private readonly AggregateCatalog _catalog;

    [ImportMany(typeof(IDataModule))] public List<Lazy<IDataModule>> Modules { get; }

    public ModuleLoader(string searchPattern = null, string directory = null)
    {
        this._catalog = new AggregateCatalog(new ComposablePartCatalog[1]
        {
            (ComposablePartCatalog)new DirectoryCatalog(directory ?? AppDomain.CurrentDomain.BaseDirectory,
                searchPattern ?? "*.dll")
        });
        this.Modules = new List<Lazy<IDataModule>>();
    }

    public void Load()
    {
        new CompositionContainer((ComposablePartCatalog)this._catalog, Array.Empty<ExportProvider>())
            .ComposeParts((object)this);
        foreach (IDataModule dataModule in this.Modules.Select<Lazy<IDataModule>, IDataModule>(
                     (Func<Lazy<IDataModule>, IDataModule>)(lazyModule => lazyModule.Value)))
            dataModule.Load();
    }
}