using System.Collections.Generic;
using System.Configuration;
using System.Data.Common;
using System.Data.Entity.Infrastructure;
using System.Data.Entity.ModelConfiguration.Conventions;
using System.Data.Objects;
using System;
using System.IO;
using System.Reflection;
using System.Data.Entity.ModelConfiguration;
using System.Data.Entity;
using EplusE.Inspire.DomainModel;

namespace EplusE.Inspire.DataAccess.EntityFramework
{
    public sealed class DbContextBuilder<T> : DbModelBuilder, IDbContextBuilder<T> where T : ExtendedDbContext
    {
        private readonly DbProviderFactory _factory;
        private readonly ConnectionStringSettings _cnStringSettings;
        private readonly bool _lazyLoadingEnabled;
        private readonly object _syncRoot=new object();
        private readonly IDictionary<Type, DbTypeMetadata> _metadata;

        public DbContextBuilder(string connectionStringName, string[] mappingAssemblies, bool lazyLoadingEnabled)
        {
            _metadata= new Dictionary<Type, DbTypeMetadata>();
            
#pragma warning disable 612,618
            Conventions.Remove<IncludeMetadataConvention>();
#pragma warning restore 612,618
            Conventions.Remove<PluralizingTableNameConvention>();

            _cnStringSettings = ConfigurationManager.ConnectionStrings[connectionStringName];

            _factory = DbProviderFactories.GetFactory(_cnStringSettings.ProviderName);
            _lazyLoadingEnabled = lazyLoadingEnabled;

            AddConfigurations(mappingAssemblies);
        }

        /// <summary>
        /// Creates a new <see cref="DbContext"/>.
        /// </summary>
        /// <c>lazyLoadingEnabled</c> if set to <c>true</c> [lazy loading enabled].
        /// <c>recreateDatabaseIfExist</c> if set to <c>true</c> [recreate database if exist].
        /// <returns></returns>
        public T BuildDbContext()
        {
            var cn = _factory.CreateConnection();
            if (cn == null)
                throw new ConfigurationErrorsException("Could not create a connection.");

            cn.ConnectionString = _cnStringSettings.ConnectionString;
            var dbModel = Build(cn);

            var ctx = dbModel.Compile().CreateObjectContext<ObjectContext>(cn);
            ctx.ContextOptions.LazyLoadingEnabled = _lazyLoadingEnabled;
            ctx.ContextOptions.ProxyCreationEnabled = false;

            var dbContext = (T)new ExtendedDbContext(ctx, true, _metadata.Values);

            if (!dbContext.DatabaseExists())
            {
                lock (_syncRoot)
                {
                    if (!dbContext.DatabaseExists())
                    {
                        dbContext.CreateDatabase();
                        File.WriteAllText(_cnStringSettings.Name + ".SQL", dbContext.CreateDatabaseScript());
                    }
                }
            }

            return dbContext;
        }

        /// <summary>
        /// Adds mapping classes contained in provided assemblies and register entities as well
        /// </summary>
        /// <param name="mappingAssemblies"></param>
        private void AddConfigurations(string[] mappingAssemblies)
        {
            if (mappingAssemblies == null || mappingAssemblies.Length == 0)
            {
                throw new ArgumentNullException("mappingAssemblies", "You must specify at least one mapping assembly");
            }

            AppDomain currentDomain = AppDomain.CurrentDomain;
            currentDomain.AssemblyResolve += AssemblyResolve;
            bool hasMappingClass = false;
            foreach (string mappingAssembly in mappingAssemblies)
            {
                Assembly asm = currentDomain.Load(MakeLoadReadyAssemblyName(mappingAssembly));

                foreach (Type type in asm.GetTypes())
                {
                    if (!type.IsAbstract)
                    {
                        if (IsMappingClass(type.BaseType))
                        {
                            hasMappingClass = true;

                            // http://areaofinterest.wordpress.com/2010/12/08/dynamically-load-entity-configurations-in-ef-codefirst-ctp5/
                            dynamic configurationInstance = Activator.CreateInstance(type);
                            Configurations.Add(configurationInstance);
                        }
                        
                        if (IsEntityClass(type))
                        {
                            if (_metadata.ContainsKey(type))
                                continue;

                            _metadata.Add(type, new DbTypeMetadata(type));
                        }
                    }
                }
            }

            currentDomain.AssemblyResolve -= AssemblyResolve;

            if (!hasMappingClass)
            {
                throw new ArgumentException("No mapping class found!");
            }
        }

        private Assembly AssemblyResolve(object sender, ResolveEventArgs args)
        {
            Assembly assembly = null;

            try
            {
                assembly = Assembly.LoadFrom(args.Name);
            }
            catch (FileNotFoundException)
            {
            }
            catch (FileLoadException)
            {
            }

            if (assembly == null)
            {
                string directory = Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location);
                string fullname = (directory != null) ? Path.Combine(directory, args.Name) : args.Name;
                assembly = Assembly.LoadFrom(fullname);
            }

            return assembly;
        }

        /// <summary>
        /// Determines whether a type is a subclass of entity mapping type
        /// </summary>
        /// <param name="mappingType">Type of the mapping.</param>
        /// <returns>
        /// 	<c>true</c> if it is mapping class; otherwise, <c>false</c>.
        /// </returns>
        private bool IsMappingClass(Type mappingType)
        {
            Type baseType = typeof(EntityTypeConfiguration<>);
            if (mappingType.IsGenericType && mappingType.GetGenericTypeDefinition() == baseType)
            {
                return true;
            }

            if ((mappingType != typeof(object)))
            {
                return IsMappingClass(mappingType.BaseType);
            }
            return false;
        }

        private bool IsEntityClass(Type entityType)
        {
            return typeof (Entity).IsAssignableFrom(entityType);
        }

        /// <summary>
        /// Ensures the assembly name is qualified
        /// </summary>
        /// <param name="assemblyName"></param>
        /// <returns></returns>
        private static string MakeLoadReadyAssemblyName(string assemblyName)
        {
            if (assemblyName == null)
                throw new ArgumentNullException("assemblyName");

            return (assemblyName.IndexOf(".dll", StringComparison.Ordinal) == -1)
                ? assemblyName.Trim() + ".dll"
                : assemblyName.Trim();
        }
    }
}
