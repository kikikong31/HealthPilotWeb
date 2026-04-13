using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Youshow.Ace.Domain.Models;

namespace HealthPilot.Domain.Entities
{
    public abstract class AuditedEntity<TKey> : BaseModel<TKey>
    {
        protected AuditedEntity() { }

        protected AuditedEntity(TKey id) : base(id)
        {
        }

        public DateTime CreationTime { get; set; } = DateTime.UtcNow;
        public DateTime? LastModificationTime { get; set; }
        public DateTime? DeletionTime { get; set; }
        public bool IsDeleted { get; set; } = false;
    }
}
