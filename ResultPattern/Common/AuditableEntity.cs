using System;
using System.Collections.Generic;
using System.Text;

namespace ResultPattern.Common
{
    public abstract class AuditableEntity:Entity
    {
        protected AuditableEntity(Guid id) : base(id)
        {

        }
        public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
        public string? CreatedBy { get; set; }
        public DateTimeOffset LastModifiedAtUtc { get; set; }
        public string? LastModifiedBy { get; set; }
    }
}
