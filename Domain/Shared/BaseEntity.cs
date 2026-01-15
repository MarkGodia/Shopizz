using System;
using System.Collections.Generic;
using System.Text;

namespace Shopizz.Domain.Shared
{
    public abstract class BaseEntity
    {
        public Guid SellerId { get; set; }
        public Guid Id { get; set; }
    }
}
