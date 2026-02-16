using System;
using System.Collections.Generic;
using System.Text;

namespace Vazhegoon.Infra.Communication
{
    public class BoolResponse : BaseResponse
    {
        public BoolResponse(bool success, string message) : base(success, message)
        {
        }
        public BoolResponse() : base(true, null)
        {
        }
    }
}
