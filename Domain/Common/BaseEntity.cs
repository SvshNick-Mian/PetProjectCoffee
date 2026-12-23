using System;
using System.Collections.Generic;
using System.Text;

namespace Domain.Common
{
    public abstract class BaseEntity
    {
        public Guid Id { get; protected set; }

        protected BaseEntity() { }

        protected BaseEntity(Guid id)
        {
            Id = id;
        }
    }
}
