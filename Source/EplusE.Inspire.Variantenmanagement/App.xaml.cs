#if (DEBUG != true)
using System.Diagnostics;
using System.Globalization;
using System.Windows.Threading;
using EplusE.Inspire.Common.Reflecton;
#endif

using System;
using System.Collections.Generic;
using System.ComponentModel.Composition;
using System.ComponentModel.Composition.Hosting;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Windows;
using EplusE.Inspire.Mvvm.Controller;
using EplusE.Inspire.Variantenmanagement.Properties;

namespace EplusE.Inspire.Variantenmanagement
{
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application
    {
        private CompositionContainer _container;
        private IEnumerable<IModuleController> _moduleControllers;

        /// <summary>
        /// <see cref="Application.OnStartup"/>
        /// </summary>
        /// <param name="e"></param>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

#if (DEBUG != true)
            // Don't handle the exceptions in Debug mode because otherwise the Debugger wouldn't
            // jump into the code when an exception occurs.
            DispatcherUnhandledException += AppDispatcherUnhandledException;
            AppDomain.CurrentDomain.UnhandledException += AppDomainUnhandledException;
#endif
            ISet<string> assemblies = new HashSet<string>();
            var catalog = new AggregateCatalog();
            catalog.Catalogs.Add(new AssemblyCatalog(Assembly.GetExecutingAssembly()));
            assemblies.Add(Assembly.GetExecutingAssembly().Location.ToLower());

            foreach (string file in new DirectoryCatalog(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location)).LoadedFiles)
            {
                Assembly assembly = Assembly.LoadFrom(file);
                if (assemblies.Contains(assembly.Location.ToLower()))
                    throw new InvalidOperationException("Assembly is already loaded.");

                catalog.Catalogs.Add(new AssemblyCatalog(assembly));
                assemblies.Add(assembly.Location.ToLower());
            }

            // Load module assemblies as well (e.g. Reporting extension). See App.config file.
            foreach (string moduleAssembly in Settings.Default.ModuleAssemblies)
            {
                Assembly assembly = Assembly.LoadFrom(moduleAssembly);
                if (assemblies.Contains(assembly.Location.ToLower()))
                    throw new InvalidOperationException("Assembly is already loaded.");

                catalog.Catalogs.Add(new AssemblyCatalog(moduleAssembly));
            }

            _container = new CompositionContainer(catalog);
            var batch = new CompositionBatch();
            batch.AddExportedValue(_container);
            _container.Compose(batch);

            _moduleControllers = _container.GetExportedValues<IModuleController>();
            foreach (IModuleController moduleController in _moduleControllers)
            {
                moduleController.Initialize();
            }

            foreach (IModuleController moduleController in _moduleControllers)
            {
                moduleController.Run();
            }
        }

        /// <summary>
        /// <see cref="Application.OnExit"/>
        /// </summary>
        /// <param name="e"></param>
        protected override void OnExit(ExitEventArgs e)
        {
            foreach (IModuleController moduleController in _moduleControllers.Reverse()) { moduleController.Shutdown(); }
            _container.Dispose();

            base.OnExit(e);
        }

#if (DEBUG != true)
        private void AppDispatcherUnhandledException(object sender, DispatcherUnhandledExceptionEventArgs e)
        {
            HandleException(e.Exception, false);
            e.Handled = true;
        }

        private static void AppDomainUnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            HandleException(e.ExceptionObject as Exception, e.IsTerminating);
        }

        private static void HandleException(Exception e, bool isTerminating)
        {
            if (e == null) { return; }

            Trace.TraceError(e.ToString());

            if (!isTerminating)
            {
                MessageBox.Show(string.Format(CultureInfo.CurrentCulture, Variantenmanagement.Properties.Resources.UnhandledException_UnknownError, e)
                    , AssemblyHelper.GetAssemblyProduct(Assembly.GetEntryAssembly()), MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }
#endif
    }
}
