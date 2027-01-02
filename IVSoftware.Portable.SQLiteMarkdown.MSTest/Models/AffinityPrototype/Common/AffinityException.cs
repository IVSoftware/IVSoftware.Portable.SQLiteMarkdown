using IVSoftware.Portable.Common.Attributes;
using IVSoftware.Portable.Common.Exceptions;
using System;
using System.ComponentModel;

namespace IVSoftware.Portable.SQLiteMarkdown.Common
{
    [Policy(typeof(AffinityException))]
    public enum AffinityPolicy
    {
        [System.ComponentModel.Description("Materialized Path Policy violation: Path must end with Id.")]
        [PolicyEnforcement(ThrowOrAdvise.ThrowHard)]
        MaterializedPathMustEndWithId,

        [System.ComponentModel.Description("Identity invariant violation: Id must be a valid Guid.")]
        [PolicyEnforcement(ThrowOrAdvise.ThrowHard)]
        IdMustBeGuid,
    }
    public class AffinityException : Exception 
    {
        public AffinityException(string message) : base(message) { }
    }
}
