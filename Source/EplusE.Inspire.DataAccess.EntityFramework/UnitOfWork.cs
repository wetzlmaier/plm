using System;
using System.Data;
using System.Data.Common;
using System.Data.Objects;
using System.Threading;
using EplusE.Inspire.Logging;

namespace EplusE.Inspire.DataAccess.EntityFramework
{
    internal class UnitOfWork : IUnitOfWork
    {
        private DbTransaction _transaction;
        private readonly ExtendedDbContext _context;

        public UnitOfWork(ExtendedDbContext context)
        {
            _context = context;
        }

        public bool IsInTransaction
        {
            get { return _transaction != null; }
        }

        public void BeginTransaction()
        {
            BeginTransaction(IsolationLevel.ReadCommitted);
        }

        public void BeginTransaction(IsolationLevel isolationLevel)
        {
            if (IsInTransaction)
            {
                throw new InvalidOperationException("Cannot begin a new transaction while an existing transaction is still running. " +
                                                "Please commit or rollback the existing transaction before starting a new one.");
            }

            OpenConnection();
            _transaction = _context.ObjectContext.Connection.BeginTransaction(isolationLevel);
            Logger.Write(new DebugLogEntry("UnitOfWork.BeginTransaction for thread '{0}'.", Thread.CurrentThread.ManagedThreadId));
        }

        public void RollBackTransaction()
        {
            if (!IsInTransaction)
            {
                throw new InvalidOperationException("Cannot roll back a transaction while there is no transaction running.");
            }

            _transaction.Rollback();
            ReleaseCurrentTransaction();
            Logger.Write(new DebugLogEntry("UnitOfWork.RollBackTransaction for thread '{0}'.", Thread.CurrentThread.ManagedThreadId));
        }

        public void CommitTransaction()
        {
            if (!IsInTransaction)
            {
                throw new InvalidOperationException("Cannot roll back a transaction while there is no transaction running.");
            }

            try
            {
                EntityLogger.LogEntities(_context);
                _context.SaveChanges();
                _transaction.Commit();
                ReleaseCurrentTransaction();
                Logger.Write(new DebugLogEntry("UnitOfWork.CommitTransaction for thread '{0}'.", Thread.CurrentThread.ManagedThreadId));
            }
            catch(Exception ex)
            {
                Logger.Write(new ExceptionLogEntry("Rolling back after exception: '{0}'.", ex.Message));
                RollBackTransaction();
                throw;
            }
        }

        public void SaveChanges()
        {
            if (IsInTransaction)
            {
                throw new InvalidOperationException("A transaction is running. Call CommitTransaction instead.");
            }
            EntityLogger.LogEntities(_context);
            _context.SaveChanges();
            Logger.Write(new DebugLogEntry("UnitOfWork.SaveChanges for thread '{0}'.", Thread.CurrentThread.ManagedThreadId));
        }

        public void SaveChanges(SaveOptions saveOptions)
        {
            if (IsInTransaction)
            {
                throw new InvalidOperationException("A transaction is running. Call CommitTransaction instead.");
            }

            EntityLogger.LogEntities(_context);
            (_context).SaveChanges(saveOptions);
            Logger.Write(new DebugLogEntry("UnitOfWork.SaveChanges for thread '{0}'.", Thread.CurrentThread.ManagedThreadId));
        }

        #region Implementation of IDisposable

        /// <summary>
        /// Performs application-defined tasks associated with freeing, releasing, or resetting unmanaged resources.
        /// </summary>
        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        /// <summary>
        /// Disposes off the managed and unmanaged resources used.
        /// </summary>
        /// <param name="disposing"></param>
        private void Dispose(bool disposing)
        {
            if (disposing && !_disposed)
            {
                if (_transaction != null)
                {
                    Logger.Write(new DebugLogEntry("UnitOfWork.Dispose with running transaction."));
                    _transaction.Dispose();
                }

                _disposed = true;
            }
        }

        private bool _disposed;
        #endregion

        private void OpenConnection()
        {
            if (_context.ObjectContext.Connection.State != ConnectionState.Open)
            {
                _context.ObjectContext.Connection.Open();
            }
        }

        /// <summary>
        /// Releases the current transaction
        /// </summary>
        private void ReleaseCurrentTransaction()
        {
            if (_transaction != null)
            {
                _transaction.Dispose();
                _transaction = null;
            }
        }
    }
}
