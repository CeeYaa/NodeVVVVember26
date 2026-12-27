using System;
using System.Collections;
using System.Collections.Generic;

namespace Microsoft.Management.Infrastructure
{
    public class CimSession : IDisposable
    {
        public static CimSession Create(string computerName) => new CimSession();
        public static CimSession Create(string computerName, Options.CimSessionOptions sessionOptions) => new CimSession();
        public IEnumerable<CimInstance> QueryInstances(string namespaceName, string queryDialect, string queryExpression)
            => Array.Empty<CimInstance>();
        public void Dispose() { }
    }

    public sealed class CimInstance : IDisposable
    {
        private CimInstance() { }
        public Generic.CimKeyedCollection<CimProperty> CimInstanceProperties => null;
        public void Dispose() { }
    }

    public abstract class CimProperty
    {
        public abstract object Value { get; set; }
    }
}

namespace Microsoft.Management.Infrastructure.Generic
{
    public abstract class CimReadOnlyKeyedCollection<T> : IEnumerable<T>
    {
        internal CimReadOnlyKeyedCollection() { }
        public abstract int Count { get; }
        public abstract T this[string itemName] { get; }
        public abstract IEnumerator<T> GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public abstract class CimKeyedCollection<T> : CimReadOnlyKeyedCollection<T>
    {
        internal CimKeyedCollection() { }
    }
}

namespace Microsoft.Management.Infrastructure.Options
{
    public enum ImpersonationType
    {
        Default = 0,
        None = 1,
        Identify = 2,
        Impersonate = 3,
        Delegate = 4
    }

    public class CimSessionOptions : IDisposable
    {
        public CimSessionOptions() { }
        protected CimSessionOptions(string protocol) { }
        public void Dispose() { Dispose(true); }
        protected virtual void Dispose(bool disposing) { }
    }

    public class DComSessionOptions : CimSessionOptions
    {
        public DComSessionOptions() { }
        public ImpersonationType Impersonation { get; set; }
    }
}
