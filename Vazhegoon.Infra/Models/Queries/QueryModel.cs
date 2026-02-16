using System;
using System.Collections.Generic;
using System.Text;

namespace Vazhegoon.Infra.Models.Queries
{
    public class QueryModel
    {
        public int Page { get; protected set; }
        public int ItemsPerPage { get; protected set; }
    }
}
