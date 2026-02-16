using AutoMapper;
using Vazhegoon.Business.Interop.Models;
using Vazhegoon.DAL.Interop.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Vazhegoon.Business.Mapper
{
    public class ModelToEntityProfile : Profile
    {
        public ModelToEntityProfile()
        {
            CreateMap<UserModel, TblUser>();
            CreateMap<WordModel, TblWord>();
        }
    }
}
